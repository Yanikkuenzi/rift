using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Input;
using Rift.Enums;
using Rift.Config;
using System;

//Leroy
namespace Rift.UpdateSystem.Systems
{

    public class AltarSystem : EntityUpdateSystem
    {
        private ComponentMapper<ItemComponent> _itemMapper;
        private ComponentMapper<TransformComponent> _transformMapper;

        private ComponentMapper<ItemStateMachineComponent> _itemFSMMapper;

        private ComponentMapper<PlayerStateMachineComponent> _playerFSMMapper;

        private ComponentMapper<CharacterComponent> _characterMapper;

        private ComponentMapper<AltarComponent> _altarMapper;

        private ComponentMapper<GamepadControllerComponent> _gamePadMapper;

        private ComponentMapper<KeyboardControllerComponent> _keyboardMapper;

        private ComponentMapper<AltarStateMachineComponent> _altarStateMachine;
        public AltarSystem() : base(Aspect.All(typeof(AltarStateMachineComponent), typeof(AltarComponent), typeof(TransformComponent)))
        {
        }

        public override void Initialize(IComponentMapperService mapperService)
        {

            _transformMapper = mapperService.GetMapper<TransformComponent>();
            _itemMapper = mapperService.GetMapper<ItemComponent>();
            _characterMapper = mapperService.GetMapper<CharacterComponent>();
            _altarMapper = mapperService.GetMapper<AltarComponent>();
            _gamePadMapper = mapperService.GetMapper<GamepadControllerComponent>();
            _itemFSMMapper = mapperService.GetMapper<ItemStateMachineComponent>();
            _playerFSMMapper = mapperService.GetMapper<PlayerStateMachineComponent>();
            _keyboardMapper = mapperService.GetMapper<KeyboardControllerComponent>();
            _altarStateMachine = mapperService.GetMapper<AltarStateMachineComponent>();
        }

        public override void Update(GameTime gameTime)
        {
            foreach (var altarEntityId in ActiveEntities)
            {
                var altarComponent = _altarMapper.Get(altarEntityId);
                var transformComponent = _transformMapper.Get(altarEntityId);

                ProcessNearbyCharacters(altarEntityId, altarComponent, transformComponent);
                var altarStateMachine = _altarStateMachine.Get(altarEntityId);
                altarStateMachine.UpdateState(altarComponent);
                HUDDataCollector.Singleton.WaterTeam = altarComponent.WaterProgress;
                HUDDataCollector.Singleton.FireTeam = altarComponent.FireProgress;
            }

        }

        private void ProcessNearbyCharacters(int altarEntityId, AltarComponent altarComponent, TransformComponent transformComponent)
        {
            var physicsSimulation = PhysicsSimulation.Singleton;


            var nearbyEntities = physicsSimulation.GetAllNearbyEntitiesBBox(transformComponent.Position, 3f);

            foreach (var nearbyEntity in nearbyEntities)
            {
                int characterEntityId = nearbyEntity.entityId;
                // Skip the altar itself and non character 
                if (characterEntityId == altarEntityId) continue;
                if (!_characterMapper.Has(characterEntityId)) continue;

                var characterComponent = _characterMapper.Get(characterEntityId);
                if (characterComponent == null) continue;

                // Skip characters not carrying items
                int itemId = characterComponent.Item;
                if (itemId == -1) continue;


                // Process character interaction with altar
                ProcessCharacterInteraction(characterEntityId, characterComponent, itemId, altarComponent);
            }
        }

        private void ProcessCharacterInteraction(int characterEntityId, CharacterComponent characterComponent, int itemId, AltarComponent altarComponent)
        {
            if (!_itemMapper.Has(itemId)) return;

            var itemComponent = _itemMapper.Get(itemId);
            var playerFSMComponent = _playerFSMMapper.Get(characterEntityId);

            // Check if player is trying to interact

            if (!CharacterIsInteracting(characterEntityId)) return;
            ProcessCrystalDeposit(characterComponent, itemComponent, itemId, playerFSMComponent, altarComponent);
        }

        private bool CharacterIsInteracting(int characterEntityId)
        {
            if (_gamePadMapper.Has(characterEntityId))
            {
                var gamePadComponent = _gamePadMapper.Get(characterEntityId);
                Logger.Leroy("Altar").Information("Gamepad close to alter {IsForgeInteractPressed}a",
                    gamePadComponent.IsForgeInteractPressed);
                return (gamePadComponent.IsForgeInteractPressed);
            }

            if (_keyboardMapper.Has(characterEntityId))
            {
                var keyboardComponent = _keyboardMapper.Get(characterEntityId);
                Logger.Leroy("Altar").Information("Keyboard close to altar {IsForgeInteractPressed}",
                    keyboardComponent.IsForgeInteractPressed);
                return (keyboardComponent.IsForgeInteractPressed);
            }

            return false;
        }

        private void ProcessCrystalDeposit(CharacterComponent characterComponent, ItemComponent itemComponent,
                                         int itemId, PlayerStateMachineComponent playerFSMComponent,
                                         AltarComponent altarComponent)
        {
            Teams team = characterComponent.Team;
            ItemTypes itemType = itemComponent.ItemType;
            int progressPoints = 0;
            if (itemType == ItemTypes.OrbSmall)
            {
                progressPoints = GameConfig.Crystal.WeakPoints;
            }
            else if (itemType == ItemTypes.OrbLarge)
            {
                progressPoints = GameConfig.Crystal.StrongPoints;
            }
            else
            {
                return;
            }




            Console.WriteLine($"Crystal");

            if (team == Teams.FireTeam)
            {
                altarComponent.FireProgress += progressPoints;
                Console.WriteLine($"Fire team  crystal deposited. Fire progress is now: {altarComponent.FireProgress}");
            }
            else if (team == Teams.WaterTeam)
            {
                altarComponent.WaterProgress += progressPoints;
                Console.WriteLine($"Water team  crystal deposited. Water progress is now: {altarComponent.WaterProgress}");
            }
            playerFSMComponent.DropItem();
            var itemState = _itemFSMMapper.Get(itemId);
            itemState.Fire(ItemTrigger.DestroyItem);
        }



    }



}
