using System;
using System.CodeDom;
using DefaultEcs;
using Microsoft.Xna.Framework;

using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Stateless;
public class ForgeServices
{   

    private static ForgeServices _instance;

    public static ForgeServices Singleton{
        get{
            if (_instance == null){
                throw new System.Exception("PhysicsSimulation not Initialized");
            }
            return _instance;
        }
    }

    private readonly EntitySet _itemSet;

   private ForgeServices(World world)
    {
        _itemSet = world.GetEntities()
                        .With<ItemStateMachineComponent>()
                        .AsSet();
    }


    public static void Initialize(World world){
        if (_instance != null){
            throw new InvalidOperationException("GameState Is already Initialized");
        }
        _instance = new ForgeServices(world);
    }


    public void Pause()
{
    if (_itemSet.Count == 0)
    {
        Console.WriteLine("No items to pause.");
        return;
    }

    foreach (ref readonly Entity entity in _itemSet.GetEntities())
    {
        if (entity.Has<ForgeStateMachineComponent>())
        {
            ref var forge = ref entity.Get<ForgeStateMachineComponent>();
            forge.Pause();
        }
    }
}
    public void UnPause()
    {
        if (_itemSet.Count == 0)
    {
        Console.WriteLine("No items to pause.");
        return;
    }
        foreach (ref readonly Entity entity in _itemSet.GetEntities())
        {
            if (entity.Has<ForgeStateMachineComponent>())
        {
            ref var forge = ref entity.Get<ForgeStateMachineComponent>();
            forge.Unpause();
        }
        }
    }

    // TODO: Not working yet, reset isnt called
    public void Reset() {
        foreach (ref readonly Entity entity in _itemSet.GetEntities())
        {
            if (entity.Has<ForgeComponent>()) {
                ref var forgeFSM = ref entity.Get<ForgeStateMachineComponent>();
                ref var forgeComponent = ref entity.Get<ForgeComponent>();
                forgeComponent.EmptyBuffers();
                forgeFSM.Unpause();
                forgeFSM.Reset();
                Logger.Samuel($"Forge: ").Information("reset was applied");
            }
        }
    }

   
}