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

    public class EffectSystem : AEntitySetSystem<GameTime>
    {
        public EffectSystem(World world) : base(world.GetEntities()
                                                    .With<EffectStateMachineComponent>()
                                                    .With<EffectComponent>()
                                                    .With<TransformComponent>()
                                                    .AsSet()
                                                    ){}


        protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
        {
            foreach (var effectStationEntity in entities)
            {
                if (!effectStationEntity.IsAlive) continue;
                ProcessNearbyCharacters(effectStationEntity);
                // var altarStateMachine = altarEntity.Get<AltarStateMachineComponent>();
                // altarStateMachine.UpdateState(altarComponent);
            }

        }

        private void ProcessNearbyCharacters(Entity effectStationEntity)
        {

            var physicsSimulation = PhysicsSimulation.Singleton;

            var transformComponent = effectStationEntity.Get<TransformComponent>();
            var nearbyEntities = physicsSimulation.GetAllNearbyEntitiesBBox(transformComponent.Position, 3f, PhysicsObjectType.Character);

            foreach (var nearbyEntity in nearbyEntities)
            {
                Entity characterEntity = nearbyEntity.entity;

                var characterComponent = characterEntity.Get<CharacterComponent>();
                if (characterComponent == null) continue;

                // Skip characters not carrying items
                if (!characterComponent.Item.HasValue) continue;

                // Process character interaction with altar
                ProcessCharacterInteraction(ref characterEntity, effectStationEntity);
            }
        }

        private void ProcessCharacterInteraction(ref Entity character, Entity effectStationEntity)
        {
            CharacterComponent characterComponent = character.Get<CharacterComponent>();

            // Check if player is trying to interact
            if (!CharacterIsInteracting(ref character)) return;
            // Ensure that only forged orbs can be deposited
            switch (characterComponent.Item.Value.Get<ItemComponent>().ItemType) {
                case ItemTypes.OrbSmall:
                case ItemTypes.OrbLarge:
                    ProcessCrystalDeposit(ref character, effectStationEntity);
                    break;
                default:
                    return;
            }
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

        private void ProcessCrystalDeposit(ref Entity character, Entity effectStationEntity)
        {
            CharacterComponent characterComponent = character.Get<CharacterComponent>();
            ItemComponent itemComponent = characterComponent.Item.Value.Get<ItemComponent>();
            Teams team = characterComponent.Team;
            PlayerStateMachineComponent playerFSMComponent = character.Get<PlayerStateMachineComponent>();
            bool depositedSmallOrb = itemComponent.ItemType == ItemTypes.OrbSmall;
            
            //  TODO: apply buff / debuff
            
            EntityFactory.CreateParticleSystem(effectStationEntity.Get<TransformComponent>().Position + Vector3.UnitY/* pos */, 
                                                Vector3.UnitY /* direction */, 4f /* speed */, 200f /* spawnRate */,
                                                3f /* particleLifetime */, .1f /* scale */, 1f /* systemLifetime */,
                                                2f /* speedSpread */, MathF.PI / 2 - 0.01f /* directionSpread */,
                                                1f /* particleLifetimeSpread */, .05f /* scaleSpread */,
                                                team == Teams.FireTeam ? "RedFire" : "BlueFire" /* material */,
                                                false /* affectedByGravity */);

            EntityFactory.DestoryItem(characterComponent.Item.Value);
            playerFSMComponent.DropItem();
        }

    }

}
