using System;
using DefaultEcs;
using DefaultEcs.System;
using Rift.Components.FiniteStateMachines;
using Stateless;

public sealed class ItemServices
{
    private static ItemServices _instance;

    public static ItemServices Singleton
    {
        get
        {
            if (_instance == null)
                throw new Exception("ItemServices not initialized.");
            return _instance;
        }
    }

    private readonly EntitySet _itemSet;

    private ItemServices(World world)
    {
        _itemSet = world.GetEntities()
                        .With<ItemStateMachineComponent>()
                        .AsSet();
    }

    public static void Initialize(World world)
    {
        if (_instance != null)
            throw new InvalidOperationException("ItemServices already initialized");

        _instance = new ItemServices(world);
    }

    public void Pause()
    {
        foreach (ref readonly Entity entity in _itemSet.GetEntities())
        {
            ref var item = ref entity.Get<ItemStateMachineComponent>();
            item.Pause();
        }
    }

    public void UnPause()
    {
        foreach (ref readonly Entity entity in _itemSet.GetEntities())
        {
            ref var item = ref entity.Get<ItemStateMachineComponent>();
            item.UnPause();
        }
    }

    public void DestroyAll()
    {
        foreach (ref readonly Entity entity in _itemSet.GetEntities())
        {
            ref var item = ref entity.Get<ItemStateMachineComponent>();
            item.Fire(ItemTrigger.DestroyItem);
        }
    }
}
