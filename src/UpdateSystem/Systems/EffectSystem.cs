using Microsoft.Xna.Framework;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Enums;
using Config = Rift.Config;
using System;
using DefaultEcs.System;
using DefaultEcs;
using Vector3 = System.Numerics.Vector3;
using Vector2 = System.Numerics.Vector2;
using Quaternion = System.Numerics.Quaternion;
using MathNet.Numerics.Distributions;

using Matrix = System.Numerics.Matrix4x4;
using System.Collections.Generic;
using Rift.AudioSystem;
using Rift.Config;

namespace Rift.UpdateSystem.Systems
{

    public class EffectSystem : AEntitySetSystem<GameTime>
    {
        private World _world;
        private Categorical _smallOrbEffectDist;
        private Categorical _largeOrbEffectDist;
        private Categorical _diamondEffectDist;
        private int _n_effects = Enum.GetNames(typeof(Enums.Effects)).Length;
        private float[,] _effectTimers;
        private Dictionary<int, int> _effectToOffset = new Dictionary<int, int> {
            {0,2},
            {1,4},
            {2,0},
            {3,3},
            {4,6},
            {5,5},
            {6,1},
        };

        public EffectSystem(World world) : base(world.GetEntities()
                                                    .With<EffectStateMachineComponent>()
                                                    .With<EffectComponent>()
                                                    .With<TransformComponent>()

                                                    .AsSet())
        {
            _world = world;
            Random random = new Random();
            _smallOrbEffectDist = new Categorical(Config.GameConfig.Effects.ProbabilityMassOrbSmall, random);
            _largeOrbEffectDist = new Categorical(Config.GameConfig.Effects.ProbabilityMassOrbLarge, random);
            _effectTimers = new float[2, _n_effects];
        }


        protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            foreach (var effectStationEntity in entities)
            {
                if (!effectStationEntity.IsAlive) continue;
                ProcessNearbyCharacters(effectStationEntity);
            }

            // Update remaining effect lifetime
            for (int i = 0; i < 2; ++i)
            {
                // Select and clear the correct list
                var effectList = i == (int)Enums.Teams.WaterTeam ?
                                        ref HUDDataCollector.Singleton.ActiveEffectsWater :
                                        ref HUDDataCollector.Singleton.ActiveEffectsFire;
                effectList.Clear();
                for (int j = 0; j < _n_effects; ++j)
                {
                    _effectTimers[i, j] = MathF.Max(_effectTimers[i, j] - deltaTime, 0);
                    if (_effectTimers[i, j] > 0)
                    {
                        //Logger.Leroy("Effect").Information($"Effect {i} {j} is active for {_effectTimers[i,j]} seconds");
                        //Logger.Leroy("Effect").Information($"effecttooffset {j} is {_effectToOffset[j]}");
                        effectList.Add(new Vector2(_effectToOffset[j], i));
                    }
                }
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
            switch (characterComponent.Item.Value.Get<ItemComponent>().ItemType)
            {
                case ItemTypes.OrbSmall:
                case ItemTypes.OrbLarge:
                case ItemTypes.Diamond:
                    ProcessCrystalDeposit(ref character, effectStationEntity);
                    break;
                default:
                    return;
            }
        }

        private bool CharacterIsInteracting(ref Entity character)
        {
            if (character.Has<GamepadControllerComponent>())
            {
                var gamepadControllerComponent = character.Get<GamepadControllerComponent>();
                return gamepadControllerComponent.IsForgeInteractPressed;
            }

            if (character.Has<KeyboardControllerComponent>())
            {
                var keyboardControllerComponent = character.Get<KeyboardControllerComponent>();
                return keyboardControllerComponent.IsForgeInteractPressed;
            }
            return false;
        }

        private void ProcessCrystalDeposit(ref Entity character, Entity effectStationEntity)
        {
            CharacterComponent characterComponent = character.Get<CharacterComponent>();
            ItemComponent itemComponent = characterComponent.Item.Value.Get<ItemComponent>();
            character.Get<VibrationStateMachineComponent>().Vibrate(0.1f);
            Teams team = characterComponent.Team;
            PlayerStateMachineComponent playerFSMComponent = character.Get<PlayerStateMachineComponent>();
            bool depositedSmallOrb = itemComponent.ItemType == ItemTypes.OrbSmall;
            HUDDataCollector.Singleton.TrackEffects(characterComponent, itemComponent.ItemType);

            // If diamond is deposited, activate 2x small + 1x large effect
            if (itemComponent.ItemType == ItemTypes.Diamond)
            {
                ApplyEffect(GetEffectType(true), character);
                ApplyEffect(GetEffectType(true), character);
                ApplyEffect(GetEffectType(false), character);
            }
            else
            {
                ApplyEffect(GetEffectType(depositedSmallOrb), character);
            }

            // Visualize using particles
            EntityFactory.CreateParticleSystem(effectStationEntity.Get<TransformComponent>().Position + Vector3.UnitY/* pos */,
                                                Vector3.UnitY /* direction */, 4f /* speed */, 200f /* spawnRate */,
                                                3f /* particleLifetime */, .1f /* scale */, 1f /* systemLifetime */,
                                                2f /* speedSpread */, MathF.PI / 2 - 0.01f /* directionSpread */,
                                                1f /* particleLifetimeSpread */, .05f /* scaleSpread */,
                                                team == Teams.FireTeam ? "RedFire" : "BlueFire" /* material */,
                                                false /* affectedByGravity */);

            // Get rid of the item
            EntityFactory.DestoryItem(characterComponent.Item.Value);
            playerFSMComponent.DropItem();
        }

        private Effects GetEffectType(bool depositedSmallOrb)
        {
            // Return a random effect based on orb type
            if (depositedSmallOrb) return (Effects)_smallOrbEffectDist.Sample();
            else return (Effects)_largeOrbEffectDist.Sample();
        }

        private void ApplyEffect(Effects effectType, Entity characterEntity)
        {
            CharacterComponent characterComponent = characterEntity.Get<CharacterComponent>();
            Teams ownTeam = characterComponent.Team;
            //Teams oppTeam = ownTeam;
            Teams oppTeam = characterComponent.Team == Teams.FireTeam ? Teams.WaterTeam : Teams.FireTeam;
            Logger.Leroy("Effect").Information($"Applying effect {effectType} to {characterComponent.Team}");
            switch (effectType)
            {
                case Effects.FreezeRiver:
                    FreezeRiver(oppTeam);
                    _effectTimers[(int)oppTeam, (int)effectType] = GameConfig.Bomb.RiverBombEffectDuration;
                    FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.Debuff, characterEntity.Get<TransformComponent>().Position);
                    break;
                case Effects.DecreasePlayerSpeed:
                    DecreasePlayerSpeed(oppTeam);
                    _effectTimers[(int)oppTeam, (int)effectType] += GameConfig.Player.SpeedChangeDuration;
                    FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.Debuff, characterEntity.Get<TransformComponent>().Position);
                    break;
                case Effects.IncreasePlayerSpeed:
                    IncreasePlayerSpeed(ownTeam);
                    _effectTimers[(int)ownTeam, (int)effectType] += GameConfig.Player.SpeedChangeDuration;
                    FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.PowerUp, characterEntity.Get<TransformComponent>().Position);
                    break;
                case Effects.IncreaseCraftingSpeed:
                    FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.PowerUp, characterEntity.Get<TransformComponent>().Position);
                    IncreasedCraftingSpeed(ownTeam);
                    _effectTimers[(int)ownTeam, (int)effectType] += GameConfig.Effects.CraftingSpeedChangeDuration;
                    break;
                case Effects.DeductPoints:
                    DeductPoints(oppTeam);
                    _effectTimers[(int)oppTeam, (int)effectType] += 5f;
                    FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.Debuff, characterEntity.Get<TransformComponent>().Position);
                    break;
                case Effects.DestroyItems:
                    DestroyItems(oppTeam);
                    _effectTimers[(int)oppTeam, (int)effectType] += 5f;
                    FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.Debuff, characterEntity.Get<TransformComponent>().Position);
                    break;
                case Effects.InvertControls:
                    InvertControls(oppTeam);
                    _effectTimers[(int)oppTeam, (int)effectType] += GameConfig.Effects.InvertDuration;
                    FMODSoundEffectsSystem.Instance.PlaySpatialSound(GameConfig.Audio.Debuff, characterEntity.Get<TransformComponent>().Position);
                    break;
            }
        }

        private void InvertControls(Teams team)
        {
            foreach (Entity entity in _world.GetEntities()
                            .With<CharacterComponent>().AsEnumerable())
            {
                // Don't affect own team
                if (entity.Get<CharacterComponent>().Team != team) continue;
                if (entity.Has<KeyboardControllerComponent>())
                    entity.Get<KeyboardControllerComponent>().InvertDirectionTimer += Config.GameConfig.Effects.InvertDuration;
                if (entity.Has<GamepadControllerComponent>())
                    entity.Get<GamepadControllerComponent>().InvertDirectionTimer += Config.GameConfig.Effects.InvertDuration;
                Logger.Yanik("Effect").Information($"Inverted controls");
            }
        }

        private void FreezeRiver(Teams team)
        {
            foreach (Entity entity in _world.GetEntities()
                            .With<RiverStateMachineComponent>().AsEnumerable())
            {
                // Don't affect own river
                if (entity.Get<RiverComponent>().Team != team) continue;

                var stateMachine = entity.Get<RiverStateMachineComponent>();
                stateMachine.Fire(RiverTrigger.Block);
                Logger.Yanik("Effect").Information($"River is frozen!");
            }
        }

        private void IncreasePlayerSpeed(Teams team)
        {
            foreach (Entity entity in _world.GetEntities()
                            .With<CharacterComponent>().AsEnumerable())
            {
                // Don't affect opposing team
                if (entity.Get<CharacterComponent>().Team != team) continue;
                entity.Get<PlayerSpeedStateMachineComponent>().IncreaseSpeed();
            }
            Logger.Yanik("Effect").Information($"Increased own speed!");
        }

        private void DecreasePlayerSpeed(Teams team)
        {
            foreach (Entity entity in _world.GetEntities()
                            .With<CharacterComponent>().AsEnumerable())
            {
                // Don't affect own team
                if (entity.Get<CharacterComponent>().Team != team) continue;
                entity.Get<PlayerSpeedStateMachineComponent>().DecreaseSpeed();
            }
            Logger.Yanik("Effect").Information($"Decreased opponent speed!");
        }

        private void DeductPoints(Teams team)
        {
            foreach (Entity entity in _world.GetEntities()
                            .With<AltarComponent>().AsEnumerable())
            {
                int pointsDeducted;
                switch (team)
                {
                    // Reduce the other team's points, don't go below 0
                    case Teams.FireTeam:
                        pointsDeducted = -Math.Min(entity.Get<AltarComponent>().FireProgress,
                                                    Config.GameConfig.Effects.PointsDeducted);
                        entity.Get<AltarComponent>().FireProgress += pointsDeducted;
                        HUDDataCollector.Singleton.UpdateFireProgress(pointsDeducted);
                        Logger.Yanik("Effect").Information($"Deducted points from Fire team!");
                        break;
                    case Teams.WaterTeam:
                        pointsDeducted = -Math.Min(entity.Get<AltarComponent>().WaterProgress,
                                                    Config.GameConfig.Effects.PointsDeducted);
                        entity.Get<AltarComponent>().WaterProgress += pointsDeducted;
                        HUDDataCollector.Singleton.UpdateWaterProgress(pointsDeducted);
                        Logger.Yanik("Effect").Information($"Deducted points from Water team!");
                        break;
                }
            }
        }
        private void IncreasedCraftingSpeed(Teams team)
        {
            foreach (Entity entity in _world.GetEntities()
                            .With<ForgeStateMachineComponent>()
                            .With<ForgeComponent>().AsEnumerable())
            {
                // Don't affect opposing team
                if (entity.Get<ForgeComponent>().Team != team) continue;
                entity.Get<ForgeStateMachineComponent>().SpeedUpCrafting();
            }
            Logger.Yanik("Effect").Information($"Increased crafting speed");
        }

        private void DestroyItems(Teams team)
        {
            // Make opponents drop items
            foreach (Entity entity in _world.GetEntities()
                        .With<CharacterComponent>()
                        .With<PlayerStateMachineComponent>().AsEnumerable())
            {
                // Don't affect own team
                CharacterComponent character = entity.Get<CharacterComponent>();
                PlayerStateMachineComponent fsm = entity.Get<PlayerStateMachineComponent>();
                if (character.Team != team) continue;
                if (!fsm.IsCarrying) continue;

                Entity item = fsm.IsBomb ? character.Bomb.Value : character.Item.Value;
                fsm.DropItem();
                EntityFactory.CreateParticleSystem(item.Get<TransformComponent>().Position /* Position */,
                                                   Vector3.UnitY /* direction */, 4f /* speed */, 40f /* spawnRate */,
                                                   1f /* particleLifetime */, .1f /* scale */, 1f /* systemLifetime */,
                                                   2f /* speedSpread */, MathF.PI / 2 - 0.01f /* directionSpread */,
                                                   .5f /* particleLifetimeSpread */, .05f /* scaleSpread */,
                                                   "White" /* material */,
                                                   false /* affectedByGravity */);
                EntityFactory.DestoryItem(item);
            }

            // Destroy all items in the opposing team's area
            foreach (Entity entity in _world.GetEntities()
                            .With<ItemComponent>().AsEnumerable())
            {
                if (!entity.IsAlive) continue;
                // Don't destroy items in the forge
                if (entity.Get<ItemStateMachineComponent>().lockedForge) continue;
                Vector3 pos = entity.Get<TransformComponent>().Position;

                // Don't affect opposing team
                if (team == Teams.WaterTeam && pos.Z < Config.GameConfig.Area.MiddleAreaWidth / 2) continue;
                if (team == Teams.FireTeam && pos.Z > -Config.GameConfig.Area.MiddleAreaWidth / 2) continue;
                EntityFactory.DestoryItem(entity);

                EntityFactory.CreateParticleSystem(pos /* Position */,
                                                   Vector3.UnitY /* direction */, 4f /* speed */, 40f /* spawnRate */,
                                                   1f /* particleLifetime */, .1f /* scale */, 1f /* systemLifetime */,
                                                   2f /* speedSpread */, MathF.PI / 2 - 0.01f /* directionSpread */,
                                                   .5f /* particleLifetimeSpread */, .05f /* scaleSpread */,
                                                   "White" /* material */,
                                                   false /* affectedByGravity */);
            }
            Logger.Yanik("Effect").Information($"Destroyed opponent's items!");
        }
    }
}