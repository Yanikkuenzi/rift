using System;
using System.DirectoryServices;
using System.Numerics;
using BepuPhysics.Collidables;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;
using Rift.Components;
using Rift.Components.FiniteStateMachines;
using Rift.Components.Render;
using Rift.Config;

public static class EntityFactory
{

    private static World _world;
    private static PhysicsSimulation _physicsSimulation;

    private static bool _isInit = false;
    public static void Initialize(World world, PhysicsSimulation physicsSimulation)
    {
        _world = world;
        _physicsSimulation = physicsSimulation;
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
    public static Entity CreateCharacterEntity(Vector3 position, Matrix4x4 rotation, Vector3 scale, string characterName, Rift.Enums.Players player, Rift.Enums.Teams team, int materialIndex, RenderComponent renderComponent, bool isGamePad = false)
    {
        var entity = CreateEmptyEntity();

        var transformComponent = new TransformComponent(position, rotation, scale);
        var renderInstanceComponent = new RenderInstanceComponent(renderComponent, materialIndex);
        var movementComponent = new MovementComponent(GameConfig.Player.BaseMovementSpeed);
        var characterComponent = new CharacterComponent(player, team, characterName, 1);
        var stateMachineComponent = new PlayerStateMachineComponent(characterComponent);

        if (isGamePad)
        {
            var controller = new GamepadControllerComponent();
            entity.Attach(controller);
        }
        else
        {
            var controller = new KeyboardControllerComponent();
            entity.Attach(controller);
        }

        entity.Attach(transformComponent);
        entity.Attach(movementComponent);
        entity.Attach(characterComponent);
        entity.Attach(renderInstanceComponent);
        entity.Attach(stateMachineComponent);

        if (!_physicsSimulation.hasShape("character"))
        {
            Capsule characterCapsule = new Capsule(1.0f, 2.0f); // Height 2, radius 1
            _physicsSimulation.AddShape("character", characterCapsule);
        }

        _physicsSimulation.AddDynamicEntity(entity, "character", position, CollisionLayerMask.Character | CollisionLayerMask.Environment, PhysicsObjectType.Character);

        return entity;
    }

    public static Entity CreateWall(Vector3 position, Matrix4x4 rotation, Vector3 scale, Vector3 physicsPos, string physicsShapeKey, int materialIndex, RenderComponent renderComponent)
    {
        if (!_physicsSimulation.hasShape(physicsShapeKey))
        {
            throw new Exception($"No physics Object with key '{physicsShapeKey}' in physics simulation");
        }
        var entity = CreateEmptyEntity();

        var transformComponent = new TransformComponent(position, rotation, scale);
        var renderInstanceComponent = new RenderInstanceComponent(renderComponent, materialIndex);
        entity.Attach(transformComponent);
        entity.Attach(renderInstanceComponent);
        _physicsSimulation.AddStaticEntity(entity, physicsShapeKey, physicsPos, Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);

        return entity;
    }

    public static Entity CreateItem(Vector3 position, Matrix4x4 rotation, Vector3 scale, Vector3 physicsPos, string physicsShapeKey, int materialIndex, Rift.Enums.ItemTypes itemType, RenderComponent renderComponent)
    {
        if (!_physicsSimulation.hasShape(physicsShapeKey))
        {
            throw new Exception($"No physics Object with key '{physicsShapeKey}' in physics simulation");
        }
        var entity = CreateEmptyEntity();
        var transformComponent = new TransformComponent(position, rotation, scale);
        var renderInstanceComponent = new RenderInstanceComponent(renderComponent, materialIndex);
        var stateMachineComponent = new ItemStateMachineComponent();
        var itemComponent = new ItemComponent(itemType, _physicsSimulation);
        var movementComponent = new MovementComponent(0f);

        entity.Attach(transformComponent);
        entity.Attach(renderInstanceComponent);
        entity.Attach(stateMachineComponent);
        entity.Attach(movementComponent);
        entity.Attach(itemComponent);

        _physicsSimulation.AddKinematicEntity(entity, physicsShapeKey, physicsPos, CollisionLayerMask.Item | CollisionLayerMask.Sensor, PhysicsObjectType.Item);

        return entity;

    }
}