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
using BepuPhysics;
using System.Collections.Generic;

using Vector2 = System.Numerics.Vector2;
using Rift.Loaders;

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
        if (team == Teams.FireTeam)
        {
            animationComponent.MaterialIndex = AssetLoader.Singleton.GetMaterialIndex("Red");
        }
        else
        {
            animationComponent.MaterialIndex = AssetLoader.Singleton.GetMaterialIndex("Blue");

        }
        var transformComponent = new TransformComponent(position, rotation, scale);
        // var renderInstanceComponent = new RenderInstanceComponent(renderComponent, material);
        var movementComponent = new MovementComponent(GameConfig.Player.BaseMovementSpeed);
        var characterComponent = new CharacterComponent(player, team, characterName, 1);
        var stateMachineComponent = new PlayerStateMachineComponent(entity, characterComponent);
        var speedStateMachineComponent = new PlayerSpeedStateMachineComponent();
        stateMachineComponent.animationRuntime = animationComponent;
        speedStateMachineComponent.animationRuntime = animationComponent;
        if (isGamePad)
        {
            PlayerIndex playerIndex = PlayerIndex.One;
            if (Rift.Enums.Players.Player2 == player)
            {
                playerIndex = PlayerIndex.Three;
            }
            else if (Rift.Enums.Players.Player3 == player)
            {
                playerIndex = PlayerIndex.Two;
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
        // entity.Set(renderInstanceComponent);
        entity.Set(stateMachineComponent);
        entity.Set(characterComponent);
        entity.Set(animationComponent);
        entity.Set(speedStateMachineComponent);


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

    public static Entity CreateBomb(Vector3 position, Matrix4x4 rotation, Vector3 scale, Rift.Enums.BombTypes bombType, RenderComponent renderComponent)
    {
        string physicsShapeKey = "bomb";
        string material = "BombMaterial";
        Logger.Yanik("Bomb").Information($"Create bomb entity at {position} with scale {scale}");
        var physicsSimulation = PhysicsSimulation.Singleton;
        if (!physicsSimulation.hasShape(physicsShapeKey))
        {
            Box bombBox = new Box(scale.X, scale.Y, scale.Z);
            // Box bombBox = new Box(position.X, position.Y, position.Z);
            physicsSimulation.AddShape(physicsShapeKey, bombBox);
        }

        // Create the target entity for the bomb first and 
        // pass it as a reference to the bomb component
        var targetEntity = CreateEmptyEntity();
        // Initialize target at the center of the map
        var targetComponent = new TargetComponent();
        var targetTransformComponent = new TransformComponent(Vector3.UnitY, Matrix4x4.Identity, new Vector3(10f, .1f, 10f));
        var targetMovementComponent = new MovementComponent(GameConfig.Bomb.AimingSpeed);
        var targetRenderComponent = new RenderComponent("cube", "MatBlinn");
        var targetInstanceRenderComponent = new RenderInstanceComponent(targetRenderComponent, "Red");
        targetInstanceRenderComponent.IsVisible = false;
        var targetRenderKey = new RenderKeyComponent();
        targetRenderKey.renderComponent = targetRenderComponent;

        targetEntity.Set(targetComponent);
        targetEntity.Set(targetTransformComponent);
        targetEntity.Set(targetInstanceRenderComponent);
        targetEntity.Set(targetMovementComponent);
        targetEntity.Set(targetRenderKey);


        var bombEntity = CreateEmptyEntity();
        var transformComponent = new TransformComponent(position, rotation, scale);
        var renderInstanceComponent = new RenderInstanceComponent(renderComponent, material);
        var itemComponent = new BombComponent(bombType, targetEntity);
        var stateMachineComponent = new BombStateMachineComponent(itemComponent.CountdownDuration, itemComponent.ExplosionDuration);
        var movementComponent = new MovementComponent();
        var renderKey = new RenderKeyComponent();
        renderKey.renderComponent = renderComponent;

        bombEntity.Set(renderKey);
        bombEntity.Set(transformComponent);
        bombEntity.Set(renderInstanceComponent);
        bombEntity.Set(stateMachineComponent);
        bombEntity.Set(movementComponent);
        bombEntity.Set(itemComponent);

        physicsSimulation.AddKinematicEntity(bombEntity, physicsShapeKey, position, CollisionLayerMask.Sensor, PhysicsObjectType.Bomb);

        Logger.Yanik("Bomb").Information($"Creat bomb entity at {position}");
        return bombEntity;
    }

    public static void DestoryItem(Entity entity)
    {
        Logger.Maddie("Destroying Item").Information("destroyed");


        var transformComponent = entity.Get<TransformComponent>();

        AreaComponent area = AreaComponent.GetAreaetAreaOfGlobalPosition(transformComponent.Position);
        bool removed = area._itemGrid.RemoveEntity(transformComponent.Position);

        if (!removed)
        {
            Logger.Maddie("Item").Error($"Failed to remove item {entity} from area {area._area_type}");
            //throw new Exception($"Failed to remove item {entity} from area {area._area_type}");
        }

        // var renderInstanceComponent = entity.Get<RenderInstanceComponent>();
        // var stateMachineComponnet = entity.Get<ItemStateMachineComponent>();
        // var movementComponent = entity.Get<MovementComponent>();
        // var itemComponent = entity.Get<ItemComponent>();

        entity.Remove<TransformComponent>();
        entity.Remove<RenderInstanceComponent>();
        entity.Remove<ItemStateMachineComponent>();
        entity.Remove<MovementComponent>();
        entity.Remove<ItemComponent>();

        var physicsSimulation = PhysicsSimulation.Singleton;
        physicsSimulation.RemoveKinematicPhysicsEntity(entity);
        if (entity.Has<BombComponent>())
        {
            Entity target = entity.Get<BombComponent>().TargetEntity;
            target.Dispose();
        }

        entity.Dispose();
    }

    public static Entity CreateParticleSystem(Vector3 position, Vector3 direction, float speed, float spawnRate,
                                                float particleLifetime, float scale, float systemLifetime = Single.MaxValue,
                                                float speedSpread = 0, float directionSpread = 0,
                                                float particleLifetimeSpread = 0, float scaleSpread = 0, string material = "DarkGray",
                                                bool affectedByGravity = true)
    {
        Entity entity = CreateEmptyEntity();
        ParticleSystemComponent particleSystemComponent = new ParticleSystemComponent(direction, speed, particleLifetime,
                                                                        scale, spawnRate, speedSpread, directionSpread,
                                                                        particleLifetimeSpread, scaleSpread, material, affectedByGravity);
        TransformComponent transformComponent = new TransformComponent(position, Matrix4x4.Identity, Vector3.One);
        ParticleSystemStateMachineComponent stateMachineComponent = new ParticleSystemStateMachineComponent(systemLifetime);

        entity.Set(particleSystemComponent);
        entity.Set(stateMachineComponent);
        entity.Set(transformComponent);

        return entity;
    }

    public static Entity CreateParticle(Vector3 position, Vector3 scale,
                                        Vector3 velocity, float lifetime,
                                        string material = "DarkGray", bool affectedByGravity = true)
    {
        string physicsShapeKey = "particle";
        var physicsSimulation = PhysicsSimulation.Singleton;

        // Create entity, components and add them to the entity
        Entity entity = CreateEmptyEntity();
        ParticleComponent particleComponent = new ParticleComponent();
        TransformComponent transformComponent = new TransformComponent(position, Matrix4x4.Identity, scale);
        ParticleStateMachineComponent stateMachineComponent = new ParticleStateMachineComponent(lifetime);
        RenderComponent renderComponent = new RenderComponent("cube", "MatBlinn");
        RenderInstanceComponent renderInstanceComponent = new RenderInstanceComponent(renderComponent, material);
        MovementComponent movementComponent = new MovementComponent();
        movementComponent.Velocity = velocity;
        RenderKeyComponent renderKey = new RenderKeyComponent();
        renderKey.renderComponent = renderComponent;
        // StatusBarComponent statusBarComponent = new StatusBarComponent(new List<StatusBar> { 
        //     new StatusBar(position, 1f, "StatusBar", Vector2.Zero) });

        entity.Set(renderKey);
        entity.Set(particleComponent);
        entity.Set(transformComponent);
        entity.Set(stateMachineComponent);
        entity.Set(renderInstanceComponent);
        entity.Set(movementComponent);
        // entity.Set(statusBarComponent);

        // Add the particle to the physics simulation
        if (!physicsSimulation.hasShape(physicsShapeKey))
        {
            Box particleBox = new Box(scale.X, scale.Y, scale.Z);
            physicsSimulation.AddShape(physicsShapeKey, particleBox);
        }
        physicsSimulation.AddDynamicEntity(entity, physicsShapeKey, position, CollisionLayerMask.None,
                        affectedByGravity ? PhysicsObjectType.Particle : PhysicsObjectType.FloatingObject);


        // Give the particle some initial velocity
        DynamicPhysicsComponent physicsComponent = entity.Get<DynamicPhysicsComponent>();
        BodyHandle bodyHandle = physicsComponent.Body.Handle;
        BodyReference bodyReference = physicsSimulation.PhysicsSim.Bodies.GetBodyReference(bodyHandle);
        physicsSimulation.PhysicsSim.Awakener.AwakenBody(bodyHandle);
        bodyReference.ApplyLinearImpulse(velocity);

        return entity;
    }


    public static void DestroyCharacter(Entity entity)
    {
        Logger.Bruce("Destroying Character").Information("destroyed");

        entity.Remove<TransformComponent>();
        entity.Remove<RenderInstanceComponent>();
        entity.Remove<PlayerStateMachineComponent>();
        entity.Remove<MovementComponent>();
        entity.Remove<CharacterComponent>();

        var physicsSimulation = PhysicsSimulation.Singleton;
        physicsSimulation.RemoveDynamicPhysicsEntity(entity);

        entity.Dispose();
    }



    public static Entity CreateTerrain(Vector3 position, Matrix4x4 rotation, Vector3 scale, RenderComponent renderComponent, RenderInstanceComponent renderInstanceComponent)
    {

        Random random = new Random();

        var physicsShapeKey = "terrainBox";
        var physicsSimulation = PhysicsSimulation.Singleton;
        if (!physicsSimulation.hasShape(physicsShapeKey))
        {
            Box terrainBox = new Box(scale.X, scale.Y, scale.Z);
            physicsSimulation.AddShape(physicsShapeKey, terrainBox);
        }

        Terrain terrainType = Terrain.Normal;

        var spawnChance = random.NextDouble();
        if (spawnChance <= GameConfig.Item.TerrainDropChance)
        {
            terrainType = Terrain.HasItem;
        }


        var entityTerrain = _world.CreateEntity();
        var transformComponent = new TransformComponent(position, rotation, scale);
        TerrainComponent terrainComponent = new TerrainComponent(position, scale, terrainType);
        TerrainStateMachineComponent terrainStateMachineComponent = new TerrainStateMachineComponent();

        entityTerrain.Set(transformComponent);
        entityTerrain.Set(terrainStateMachineComponent);
        entityTerrain.Set(renderInstanceComponent);
        entityTerrain.Set(terrainComponent);

        var renderKey = new RenderKeyComponent();
        renderKey.renderComponent = renderComponent;
        entityTerrain.Set(renderKey);

        if (!physicsSimulation.hasShape("terrainBox"))
        {
            Box terrainBox = new Box(transformComponent.Scale.X, transformComponent.Scale.Y, transformComponent.Scale.Z);
            physicsSimulation.AddShape("terrainBox", terrainBox);
        }

        physicsSimulation.AddStaticEntity(entityTerrain, "terrainBox", new Vector3(transformComponent.Position.X, transformComponent.Position.Y, transformComponent.Position.Z), Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Environment);

        return entityTerrain;
    }

    public static void DestroyTerrain(Entity entity)
    {

        var transformComponent = entity.Get<TransformComponent>();

        AreaComponent area = AreaComponent.GetAreaetAreaOfGlobalPosition(transformComponent.Position);
        bool removed = area._itemGrid.RemoveEntity(transformComponent.Position);

        if (!removed)
        {
            Logger.Aimen("Item").Error($"Failed to remove item {entity} from area {area._area_type}");
            //throw new Exception($"Failed to remove item {entity} from area {area._area_type}");
        }

        Logger.Aimen("Destroying Terrain").Information("destroyed");

        entity.Remove<TransformComponent>();
        entity.Remove<TerrainComponent>();
        entity.Remove<TerrainStateMachineComponent>();

        var physicsSimulation = PhysicsSimulation.Singleton;
        physicsSimulation.RemoveStaticPhysicsEntity(entity);

        entity.Dispose();
    }
}