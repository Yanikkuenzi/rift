using Microsoft.Xna.Framework;

using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Enums;
using Rift.Config;
using System;
using DefaultEcs.System;
using DefaultEcs;
using SharpDX.XInput;
using Rift.AudioSystem;
using Vector3 = System.Numerics.Vector3;

//Leroy
namespace Rift.UpdateSystem.Systems
{

    public class AltarSystem : AEntitySetSystem<GameTime>
    {
        public AltarSystem(World world) : base(world.GetEntities()
                                                    .With<AltarStateMachineComponent>()
                                                    .With<AltarComponent>()
                                                    .With<TransformComponent>()
                                                    .AsSet()
                                                    ){}


        protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
        {
            foreach (var altarEntity in entities)
            {
                if (!altarEntity.IsAlive) continue;
                var altarComponent = altarEntity.Get<AltarComponent>();
                var transformComponent = altarEntity.Get<TransformComponent>();

                ProcessNearbyCharacters(altarEntity, altarComponent, transformComponent);
                var altarStateMachine = altarEntity.Get<AltarStateMachineComponent>();
                altarStateMachine.UpdateState(altarComponent);
            }

        }

        private void ProcessNearbyCharacters(Entity altarEntity, AltarComponent altarComponent, TransformComponent transformComponent)
        {
            var physicsSimulation = PhysicsSimulation.Singleton;


            var nearbyEntities = physicsSimulation.GetAllNearbyEntitiesBBox(transformComponent.Position, 3f);

            foreach (var nearbyEntity in nearbyEntities)
            {
                Entity characterEntity = nearbyEntity.entity;
                // Skip the altar itself and non character 
                if (characterEntity == altarEntity) continue;
                if (!characterEntity.Has<CharacterComponent>()) continue;

                var characterComponent = characterEntity.Get<CharacterComponent>();
                if (characterComponent == null) continue;

                // Skip characters not carrying items
                Entity? itemId = characterComponent.Item;
                if (itemId == null) continue;


                // Process character interaction with altar
                ProcessCharacterInteraction(ref characterEntity, characterComponent, itemId.Value, altarComponent);
            }
        }

        private void ProcessCharacterInteraction(ref Entity character, CharacterComponent characterComponent, Entity item, AltarComponent altarComponent)
        {
            if (!item.Has<ItemComponent>()) return;
            var itemComponent = item.Get<ItemComponent>();
            var itemFsm = item.Get<ItemStateMachineComponent>();
            var playerFSMComponent = character.Get<PlayerStateMachineComponent>();
            Logger.Leroy("AltarSystem").Information($"Character {characterComponent.Team} is trying to deposit item {itemComponent.ItemType}");

            if (!CharacterIsInteracting(ref character)) return;
            ProcessCrystalDeposit(character, itemComponent, item, playerFSMComponent, altarComponent);
        }

        private bool CharacterIsInteracting(ref Entity character)
        {
            if (character.Has<GamepadControllerComponent>()){
                var gamepadControllerComponent = character.Get<GamepadControllerComponent>();
                return gamepadControllerComponent.IsForgeInteractPressed;
            }

            if (character.Has<KeyboardControllerComponent>()){
                var keyboardControllerComponent = character.Get<KeyboardControllerComponent>();
                return keyboardControllerComponent.IsForgeInteractPressed;
            }

            return false;
        }

        private void ProcessCrystalDeposit(Entity playerEntity, ItemComponent itemComponent,
                                         Entity item, PlayerStateMachineComponent playerFSMComponent,
                                         AltarComponent altarComponent)
        {
            CharacterComponent characterComponent = playerEntity.Get<CharacterComponent>();
            Teams team = characterComponent.Team;
            ItemTypes itemType = itemComponent.ItemType;
            
            var itemState = item.Get<ItemStateMachineComponent>();
            int progressPoints = 0;
            
            if (itemType == ItemTypes.OrbSmall)
            {
                progressPoints = GameConfig.Crystal.WeakPoints;
                HUDDataCollector.Singleton.TrackSmallOrbs(characterComponent);
                FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.StandardOrb);
                playerEntity.Get<VibrationStateMachineComponent>().Vibrate(.3);
            }
            else if (itemType == ItemTypes.OrbLarge)
            {
                progressPoints = GameConfig.Crystal.StrongPoints;
                HUDDataCollector.Singleton.TrackLargeOrbs(characterComponent);
                FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.LargeOrb);
                playerEntity.Get<VibrationStateMachineComponent>().Vibrate(.5);
            }
            else
            {
                return;
            }

            if (team == Teams.FireTeam)
            {

                altarComponent.FireProgress += progressPoints;
                HUDDataCollector.Singleton.UpdateFireProgress(progressPoints);
                Console.WriteLine($"Fire team  crystal deposited. Fire progress is now: {altarComponent.FireProgress}");
            }
            else if (team == Teams.WaterTeam)
            {
                altarComponent.WaterProgress += progressPoints;
                HUDDataCollector.Singleton.UpdateWaterProgress(progressPoints);
                Console.WriteLine($"Water team  crystal deposited. Water progress is now: {altarComponent.WaterProgress}");
            }
            
            EntityFactory.CreateParticleSystem(Vector3.UnitY * 7/* pos */, 
                                                Vector3.UnitY /* direction */, 4f /* speed */, 200f /* spawnRate */,
                                                3f /* particleLifetime */, .1f /* scale */, 1f /* systemLifetime */,
                                                2f /* speedSpread */, MathF.PI / 2 - 0.01f /* directionSpread */,
                                                1f /* particleLifetimeSpread */, .05f /* scaleSpread */,
                                                team == Teams.FireTeam ? "RedFire" : "BlueFire" /* material */,
                                                false /* affectedByGravity */);

            playerFSMComponent.DropItem();
            EntityFactory.DestoryItem(item);
        }

    }

}
