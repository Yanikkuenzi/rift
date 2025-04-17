using System;
using System.DirectoryServices;
using System.Numerics;
using BepuPhysics.Collidables;
using Microsoft.Xna.Framework;
using Vector3 = System.Numerics.Vector3;
using Quaternion = System.Numerics.Quaternion;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Components.Render;
using Rift.Config;
using Rift.Enums;
using DefaultEcs;
using SharpDX.Win32;
using SharpDX.MediaFoundation;

public static class EntityFactory
{

    private static World _world;

    private static bool _isInit = false;
    public static void Initialize(World world)
    {
        _world = world;
        _isInit = true;
    }

    private static Entity CreateEmptyEntity()
    {
        if (!_isInit)
        {
            throw new Exception("The Entity Factory Must first be initialized before creating entities");
        }
        return _world.CreateEntity();
    }

    public static Entity CreateCharacterEntity(Vector3 position, Matrix4x4 rotation, Vector3 scale,
                                               string characterName, Rift.Enums.Players player, string material,
                                               RenderComponent renderComponent, Teams team, bool isGamePad = false)
    {
        var physicsSimulation = PhysicsSimulation.Singleton;
        var entity = CreateEmptyEntity();


        var animationComponent = new AnimationRuntimeComponent("Character", true, 1);
        var transformComponent = new TransformComponent(position, rotation, scale);
        // var renderInstanceComponent = new RenderInstanceComponent(renderComponent, material);
        var movementComponent = new MovementComponent(GameConfig.Player.BaseMovementSpeed);
        var characterComponent = new CharacterComponent(player, Rift.Enums.Teams.FireTeam, characterName, 1);
        var stateMachineComponent = new PlayerStateMachineComponent(characterComponent);
        stateMachineComponent.animationRuntime = animationComponent;
        if (isGamePad)
        {
            PlayerIndex playerIndex = PlayerIndex.One;
            if (Rift.Enums.Players.Player2 == player)
            {
                playerIndex = PlayerIndex.Two;
            }
            else if (Rift.Enums.Players.Player3 == player)
            {
                playerIndex = PlayerIndex.Three;
            }
            else if (Rift.Enums.Players.Player4 == player)
            {
                playerIndex = PlayerIndex.Four;
            }
            var controller = new GamepadControllerComponent(playerIndex);
            entity.Set(controller);
        }
        else
        {
            var controller = new KeyboardControllerComponent();
            entity.Set(controller);
        }

        entity.Set(transformComponent);
        entity.Set(movementComponent);
        entity.Set(characterComponent);
        // entity.Attach(renderInstanceComponent);
        entity.Set(stateMachineComponent);
        entity.Set(animationComponent);

        if (!physicsSimulation.hasShape("character"))
        {
            //Capsule characterCapsule = new Capsule(0.5f, 0.5f); // Height 2, radius 1
            Box characterCapsule = new Box(scale.X, scale.Y, scale.Z); // Height 2, radius 1
            physicsSimulation.AddShape("character", characterCapsule);
        }

        CollisionLayerMask collisionLayerMask = CollisionLayerMask.Character | CollisionLayerMask.Environment;
        collisionLayerMask |= team == Teams.FireTeam ? CollisionLayerMask.FireTeam : CollisionLayerMask.WaterTeam;
        Console.WriteLine($"Collision Layer Mask: {collisionLayerMask}");
        physicsSimulation.AddDynamicEntity(entity, "character", position, collisionLayerMask, PhysicsObjectType.Character);
        return entity;
    }

    public static Entity CreateWall(Vector3 position, Matrix4x4 rotation, Vector3 scale, Vector3 physicsPos, string physicsShapeKey, string material, RenderComponent renderComponent)
    {
        var physicsSimulation = PhysicsSimulation.Singleton;
        if (!physicsSimulation.hasShape(physicsShapeKey))
        {
            throw new Exception($"No physics Object with key '{physicsShapeKey}' in physics simulation");
        }
        var entity = CreateEmptyEntity();

        var transformComponent = new TransformComponent(position, rotation, scale);
        var renderInstanceComponent = new RenderInstanceComponent(renderComponent, material);
        entity.Set(transformComponent);
        entity.Set(renderInstanceComponent);
        physicsSimulation.AddStaticEntity(entity, physicsShapeKey, physicsPos, Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);

        var renderKey = new RenderKeyComponent();
        renderKey.renderComponent = renderComponent;
        entity.Set(renderKey);

        return entity;
    }

    public static Entity CreateItem(Vector3 position, Matrix4x4 rotation, Vector3 scale, Vector3 physicsPos, string physicsShapeKey, string material, Rift.Enums.ItemTypes itemType, RenderComponent renderComponent)
    {
        var physicsSimulation = PhysicsSimulation.Singleton;
        if (!physicsSimulation.hasShape(physicsShapeKey))
        {
            throw new Exception($"No physics Object with key '{physicsShapeKey}' in physics simulation");
        }
        var entity = CreateEmptyEntity();
        var transformComponent = new TransformComponent(position, rotation, scale);
        var renderInstanceComponent = new RenderInstanceComponent(renderComponent, material);
        var stateMachineComponent = new ItemStateMachineComponent();
        var itemComponent = new ItemComponent(itemType, physicsSimulation);
        var movementComponent = new MovementComponent(0f);

        stateMachineComponent.Fire(ItemTrigger.StartTimer);

        entity.Set(transformComponent);
        entity.Set(renderInstanceComponent);
        entity.Set(stateMachineComponent);
        entity.Set(movementComponent);
        entity.Set(itemComponent);

        var renderKey = new RenderKeyComponent();
        renderKey.renderComponent = renderComponent;
        entity.Set(renderKey);

        physicsSimulation.AddKinematicEntity(entity, physicsShapeKey, physicsPos, CollisionLayerMask.Item | CollisionLayerMask.Sensor, PhysicsObjectType.Item);

        return entity;

    }

    public static Entity CreateBomb(Vector3 position, Matrix4x4 rotation, Vector3 scale, Vector3 physicsPos, string physicsShapeKey, string material, Rift.Enums.BombTypes bombType, RenderComponent renderComponent)
    {
        var physicsSimulation = PhysicsSimulation.Singleton;
        if (!physicsSimulation.hasShape(physicsShapeKey))
        {
            throw new Exception($"No physics Object with key '{physicsShapeKey}' in physics simulation");
        }
        var entity = CreateEmptyEntity();
        var transformComponent = new TransformComponent(position, rotation, scale);
        var renderInstanceComponent = new RenderInstanceComponent(renderComponent, material);
        var stateMachineComponent = new BombStateMachineComponent();
        var itemComponent = new BombComponent(bombType);
        var movementComponent = new MovementComponent(0f);

        var renderKey = new RenderKeyComponent();
        renderKey.renderComponent = renderComponent;
        entity.Set(renderKey);
        entity.Set(transformComponent);
        entity.Set(renderInstanceComponent);
        entity.Set(stateMachineComponent);
        entity.Set(movementComponent);
        entity.Set(itemComponent);

        physicsSimulation.AddKinematicEntity(entity, physicsShapeKey, physicsPos, CollisionLayerMask.Item | CollisionLayerMask.Sensor, PhysicsObjectType.Item);

        return entity;
    }

    public static void DestoryItem(Entity entity){
        Logger.Bruce("Destroying Item").Information("destroyed");


        // var transformComponent = entity.Get<TransformComponent>();
        // var renderInstanceComponent = entity.Get<RenderInstanceComponent>();
        // var stateMachineComponnet = entity.Get<ItemStateMachineComponent>();
        // var movementComponent = entity.Get<MovementComponent>();
        // var itemComponent = entity.Get<ItemComponent>();

        entity.Remove<TransformComponent>();
        entity.Remove<RenderInstanceComponent>();
        entity.Remove<ItemStateMachineComponent>();
        entity.Remove<MovementComponent>();
        entity.Remove<ItemComponent>();
        entity.Remove<KinematicPhysicsComponent>();

        var physicsSimulation = PhysicsSimulation.Singleton;
        physicsSimulation.RemoveKinematicPhysicsEntity(entity);
        // transformComponent?.Dispose();
        // renderInstanceComponent?.Dispose();
        // stateMachineComponnet?.Dispose();
        // movementComponent?.Dispose();
        // itemComponent?.Dispose();

        entity.Dispose();
    }
}