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

        private PhysicsSimulation _physicsSimulation;

        public AltarSystem(PhysicsSimulation physicsSimulation) : base(Aspect.All(typeof(AltarStateMachineComponent), typeof(AltarComponent), typeof(TransformComponent)))
        {
            _physicsSimulation = physicsSimulation;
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
        }

        public override void Update(GameTime gameTime)
        {
            foreach (var entity in ActiveEntities)
            {
                var altarComponent = _altarMapper.Get(entity);
                var transform = _transformMapper.Get(entity);

                var nearbyEntities = _physicsSimulation.GetAllNearbyEntitiesBBox(transform.Position, 5f);

                foreach (var nearbyEntity in nearbyEntities)
                {
                    if (nearbyEntity.entityId == entity) continue; //skip altar

                    if (_characterMapper.Has(nearbyEntity.entityId))
                    {

                        var characterComponent = _characterMapper.Get(nearbyEntity.entityId);
                        var playerFSMComponent = _playerFSMMapper.Get(nearbyEntity.entityId);
                        if (characterComponent == null)
                        {
                            Console.WriteLine($"null");
                            continue;
                        }

                        int itemId = characterComponent.Item;

                        if (itemId == -1) continue; // Player does not carry an item

                        if (_itemMapper.Has(itemId))
                        {
                            var itemComponent = _itemMapper.Get(itemId);
                            var gamePadComponent = _gamePadMapper.Get(nearbyEntity.entityId);

                            if (characterComponent.Team == Enums.Teams.FireTeam)
                            {


                                if (itemComponent.ItemType == Enums.ItemTypes.OrbSmall && gamePadComponent.IsForgeInteractPressed)
                                {
                                    playerFSMComponent.DropItem();

                                    var itemState = _itemFSMMapper.Get(itemId);
                                    itemState.Fire(ItemTrigger.DestroyItem);

                                    altarComponent.FireProgress += Config.GameConfig.Crystal.WeakPoints;

                                    Console.WriteLine($"Fire weak progress is now: {altarComponent.FireProgress}");
                                }



                                if (itemComponent.ItemType == Enums.ItemTypes.OrbLarge && gamePadComponent.IsForgeInteractPressed)
                                {
                                    playerFSMComponent.DropItem();

                                    var itemState = _itemFSMMapper.Get(itemId);
                                    itemState.Fire(ItemTrigger.DestroyItem);

                                    altarComponent.FireProgress += Config.GameConfig.Crystal.StrongPoints;
                                    Console.WriteLine($"Fire strongprogress is now: {altarComponent.FireProgress}");
                                }

                            }

                            if (characterComponent.Team == Enums.Teams.WaterTeam)
                            {
                                Console.WriteLine($"Character is close");

                                if (itemComponent.ItemType == Enums.ItemTypes.OrbSmall && gamePadComponent.IsForgeInteractPressed)
                                {
                                    playerFSMComponent.DropItem();

                                    var itemState = _itemFSMMapper.Get(itemId);
                                    itemState.Fire(ItemTrigger.DestroyItem);

                                    altarComponent.FireProgress += Config.GameConfig.Crystal.WeakPoints;
                                    Console.WriteLine($"water weak progress is now: {altarComponent.FireProgress}");
                                }

                                if (itemComponent.ItemType == Enums.ItemTypes.OrbLarge && gamePadComponent.IsForgeInteractPressed)
                                {
                                    playerFSMComponent.DropItem();

                                    var itemState = _itemFSMMapper.Get(itemId);
                                    itemState.Fire(ItemTrigger.DestroyItem);

                                    altarComponent.FireProgress += Config.GameConfig.Crystal.StrongPoints;
                                    Console.WriteLine($"water strong progress is now: {altarComponent.FireProgress}");
                                }
                            }


                        }
                    }
                }


            }
        }
    }



}
