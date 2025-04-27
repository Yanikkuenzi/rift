using System;
using System.Diagnostics;
using DefaultEcs;
using DefaultEcs.System;
using Microsoft.Xna.Framework;

using Rift.Components;
using Rift.Components.FiniteStateMachines;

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
            if (!entity.IsAlive) continue;
            var stateMachine = entity.Get<ItemStateMachineComponent>();
            var itemComponent = entity.Get<ItemComponent>();
            var transform = entity.Get<TransformComponent>();
            stateMachine.UpdateState(gameTime, itemComponent.ItemType);

            if (stateMachine.CurrentState == ItemState.Destroyed)
            {
                EntityFactory.DestoryItem(entity);
                Logger.Maddie("Fix").Information("Destroying item");
            }
        }
    }

}