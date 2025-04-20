using System;
using System.Diagnostics;
using DefaultEcs;
using DefaultEcs.System;
using Microsoft.Xna.Framework;

using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Input;

// Yanik
namespace Rift.UpdateSystem.Systems;
    public class ItemSystem : AEntitySetSystem<GameTime>
    {

        public ItemSystem(World world)
        : base(world.GetEntities().With<ItemComponent>().With<ItemStateMachineComponent>().AsSet(), false)
        {
            Logger.Yanik("Item").Information("ItemSystem created");
        }

        protected override void Update(GameTime gameTime, ReadOnlySpan<Entity> entities)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (entities.IsEmpty)
            {
                Logger.Yanik("Item").Information("No active Entities in Item System");
                return;
            }

            foreach (var entity in entities)
            {

                var stateMachine = entity.Get<ItemStateMachineComponent>();
                var itemComponent = entity.Get<ItemComponent>();
                var transform = entity.Get<TransformComponent>();
                stateMachine.UpdateState(gameTime);

                if (stateMachine.CurrentState == ItemState.Destroyed)
                {
                    Logger.Aimen("Item").Information("REMOVING ITEM");
                    Logger.Maddie("Item").Information("REMOVING ITEM");
                    
                    EntityFactory.DestoryItem(entity);


                  
                    Logger.Aimen("Item").Information("REMOVED ! ITEM");
                }

            }
        }

    }