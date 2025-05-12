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
using Rift.Enums;
using Assimp;
using BepuUtilities;
using Mesh = BepuPhysics.Collidables.Mesh;

public static class EntityFactory
{

    private static World _world;

    private static Random random = new Random();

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
                                               RenderComponent renderComponent, CharacterComponent characterComponent, Teams team, bool isGamePad = false)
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
        var stateMachineComponent = new PlayerStateMachineComponent(entity, characterComponent);
        var speedStateMachineComponent = new PlayerSpeedStateMachineComponent();
        var fallingStateMachineComponent = new PlayerFallingStateMachineComponent();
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
            var vibration = new VibrationStateMachineComponent(playerIndex);
            entity.Set(controller);
            entity.Set(vibration);
        }
        else
        {
            //var controller = new KeyboardControllerComponent();
            //entity.Set(controller);
        }

        entity.Set(transformComponent);
        entity.Set(movementComponent);
        // entity.Set(renderInstanceComponent);
        entity.Set(stateMachineComponent);
        entity.Set(characterComponent);
        entity.Set(animationComponent);
        entity.Set(speedStateMachineComponent);
        entity.Set(fallingStateMachineComponent);

        if (team == Teams.FireTeam) SetHaloEffect(entity, true, new Vector3(1.0f, 0.5f, 0.3f), 1.0f, 2.0f, false);
        else if (team == Teams.WaterTeam) SetHaloEffect(entity, true, new Vector3(0.3f, 0.5f, 1.0f), 1.0f, 2.0f, false);

        var vertices = ModelLoader.Singleton.GetVertices(renderComponent.modelName);
        var indices = ModelLoader.Singleton.GetFaceIndices(renderComponent.modelName);
        Mesh mesh = MeshHitboxUtils.CreateMeshCollider(vertices, indices, physicsSimulation._bufferPool);

        if (!physicsSimulation.hasShape("character"))
        {
            //Capsule characterCapsule = new Capsule(0.5f, 0.5f); // Height 2, radius 1
            Box characterCapsule = new Box(scale.X * 1.5f, scale.Y, scale.Z * 1.5f); // Height 2, radius 1
            physicsSimulation.AddShape("character", characterCapsule);
        }

        CollisionLayerMask collisionLayerMask = CollisionLayerMask.Character | CollisionLayerMask.Environment;
        collisionLayerMask |= team == Teams.FireTeam ? CollisionLayerMask.FireTeam : CollisionLayerMask.WaterTeam;
        Console.WriteLine($"Collision Layer Mask: {collisionLayerMask}");
        physicsSimulation.AddDynamicEntity(entity, "character", renderComponent.modelName, position, collisionLayerMask, PhysicsObjectType.Character);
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

        material = "Red";
        string meshKey = "cube";
        scale = new Vector3(0.7f);

        switch (itemType)
        {
            case ItemTypes.Coal:
                material = "CharcoalGrey";
                int rockIndex = random.Next(1, 5);

                meshKey = $"rock{rockIndex}";
                //meshKey = "coal";
                break;
            case ItemTypes.Iron:
                meshKey = "metal";
                material = "MediumGrey";

                break;
            case ItemTypes.CrystalWeak:
                material = "BlueCrystal";
                int crystalIndex = random.Next(1, 7);
                meshKey = $"crystal{crystalIndex}";
                scale = new Vector3(scale.X * 2f, scale.Y * 2f, scale.Z * 2f);
                break;
            case ItemTypes.CrystalStrong:
                material = "RedCrystal";
                int crystalIndex2 = random.Next(1, 7);
                meshKey = $"crystal{crystalIndex2}";
                scale = new Vector3(scale.X * 2.2f, scale.Y * 2.2f, scale.Z * 2.2f);
                break;
            case ItemTypes.Diamond:
                material = "DiamondCrystal";
                int crystalIndex3 = random.Next(1, 7);
                meshKey = $"crystal{crystalIndex3}";
                scale = new Vector3(scale.X * 2.4f, scale.Y * 2.4f, scale.Z * 2.4f);
                //meshKey = "diamond";
                break;
            case ItemTypes.OrbSmall:
                material = "DarkGreenGlow";
                meshKey = "orb1";
                scale = new Vector3(0.3f);
                break;
            case ItemTypes.OrbLarge:
                material = "GreenGlow";
                meshKey = "orb1";
                scale = new Vector3(0.5f);
                break;
            default:
                break;
        }

        var physicsSimulation = PhysicsSimulation.Singleton;
        if (!physicsSimulation.hasShape(physicsShapeKey))
        {
            throw new Exception($"No physics Object with key '{physicsShapeKey}' in physics simulation");
        }

        renderComponent = new RenderComponent(meshKey, "MatBlinn");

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
        if (itemType == ItemTypes.OrbSmall) SetHaloEffect(entity, true, new Vector3(0.3f, 1.0f, 0.3f), 1.5f, 1.0f);
        if (itemType == ItemTypes.OrbLarge) SetHaloEffect(entity, true, new Vector3(0.5f, 1.0f, 0.5f), 2f, 1.0f);
        if (itemType == ItemTypes.Diamond) SetHaloEffect(entity, true, new Vector3(1.0f, 1.0f, 1.0f), 2.0f, 1.0f);
        if (itemType == ItemTypes.Coal || itemType == ItemTypes.Iron) SetHaloEffect(entity, true, new Vector3(1.0f, 1.3f, 1.0f), 0.5f, 1.0f);
        if (itemType == ItemTypes.CrystalStrong) SetHaloEffect(entity, true, new Vector3(1.0f, 0.5f, 0.4f), 1.5f, 1.0f);
        if (itemType == ItemTypes.CrystalWeak) SetHaloEffect(entity, true, new Vector3(0.3f, 0.6f, 0.9f), 1.3f, 1.0f);


        var renderKey = new RenderKeyComponent();
        renderKey.renderComponent = renderComponent;
        entity.Set(renderKey);

        physicsSimulation.AddKinematicEntity(entity, physicsShapeKey, physicsPos, CollisionLayerMask.Item | CollisionLayerMask.Sensor, PhysicsObjectType.Item);

        return entity;

    }

    public static Entity CreateBomb(Vector3 position, Matrix4x4 rotation, Vector3 scale, BombTypes bombType, RenderComponent renderComponent, Teams team)
    {
        string physicsShapeKey = "bomb";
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
        var targetTransformComponent = new TransformComponent(Vector3.UnitY * 1.25f, Matrix4x4.Identity, new Vector3(9f, 1f, 9f));
        var targetMovementComponent = new MovementComponent(GameConfig.Bomb.AimingSpeed);
        var targetRenderComponent = new RenderComponent("bullseye", "MatBlinn");
        var targetInstanceRenderComponent = new RenderInstanceComponent(targetRenderComponent, "VividBlue");
        if (team == Teams.FireTeam) targetInstanceRenderComponent = new RenderInstanceComponent(targetRenderComponent, "VividRed");
        targetInstanceRenderComponent.IsVisible = false;
        var targetRenderKey = new RenderKeyComponent();
        targetRenderKey.renderComponent = targetRenderComponent;

        targetEntity.Set(targetComponent);
        targetEntity.Set(targetTransformComponent);
        targetEntity.Set(targetInstanceRenderComponent);
        targetEntity.Set(targetMovementComponent);
        targetEntity.Set(targetRenderKey);

        var material = "BrightPurple";
        if (team == Teams.FireTeam) material = "SelectiveYellow";
        //if (bombType == BombTypes.RiverBomb) material = "GiantsOrange";

        var bombEntity = CreateEmptyEntity();
        var transformComponent = new TransformComponent(position, rotation, scale);
        var renderInstanceComponent = new RenderInstanceComponent(renderComponent, material);
        var itemComponent = new BombComponent(bombType, targetEntity, team);
        itemComponent.material = material;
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
        bombEntity.Set(renderComponent);

        if (team == Teams.WaterTeam) SetHaloEffect(bombEntity, true, new Vector3(1.0f, 0.3f, 0.8f), 1.0f, 1.0f);
        else SetHaloEffect(bombEntity, true, new Vector3(1.0f, 1.0f, 0.3f), 1.0f, 1.0f);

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
                                        string material = "DarkGray", bool affectedByGravity = true, string meshkey = "orb1")
    {
        string physicsShapeKey = "particle";
        var physicsSimulation = PhysicsSimulation.Singleton;

        // Create entity, components and add them to the entity
        Entity entity = CreateEmptyEntity();
        ParticleComponent particleComponent = new ParticleComponent();
        TransformComponent transformComponent = new TransformComponent(position, Matrix4x4.Identity, scale);
        ParticleStateMachineComponent stateMachineComponent = new ParticleStateMachineComponent(lifetime);
        RenderComponent renderComponent = new RenderComponent(meshkey, "MatBlinn");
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
        physicsSimulation.AddDynamicEntity(entity, physicsShapeKey, renderComponent.modelName, position, CollisionLayerMask.None,
                        affectedByGravity ? PhysicsObjectType.Particle : PhysicsObjectType.FloatingObject);


        // Give the particle some initial velocity
        DynamicPhysicsComponent physicsComponent = entity.Get<DynamicPhysicsComponent>();
        BodyHandle bodyHandle = physicsComponent.Body.Handle;
        BodyReference bodyReference = physicsSimulation.PhysicsSim.Bodies.GetBodyReference(bodyHandle);
        physicsSimulation.PhysicsSim.Awakener.AwakenBody(bodyHandle);
        bodyReference.ApplyLinearImpulse(velocity);

        return entity;
    }

    public static Entity CreateStunnedIndicator(CharacterComponent character, TransformComponent transform, Entity player)
    {

        Entity stunnedIndicator = CreateEmptyEntity();
        RenderComponent renderComponent = new RenderComponent("stunned", "MatBlinn");
        RenderInstanceComponent renderInstanceComponent;
        StunnedIndicatorComponent stunnedIndicatorComponent = new StunnedIndicatorComponent(player);
        renderInstanceComponent = new RenderInstanceComponent(renderComponent, "ShiningYellow");

        RenderKeyComponent renderKey = new RenderKeyComponent();
        renderKey.renderComponent = renderComponent;

        TransformComponent transformStrunned = new TransformComponent(
            transform.Position + new Vector3(0, 2.0f, 0),
            Matrix4x4.Identity,
            new Vector3(1f)
        );

        MovementComponent movementComponent = new MovementComponent();

        character.StunnedIndicator = stunnedIndicator;

        stunnedIndicator.Set(renderKey);
        stunnedIndicator.Set(transformStrunned);
        stunnedIndicator.Set(movementComponent);
        stunnedIndicator.Set(renderInstanceComponent);
        stunnedIndicator.Set(stunnedIndicatorComponent);
        return stunnedIndicator;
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

    public static void SetHaloEffect(this Entity entity, bool enabled, Vector3 color, float intensity = 1.0f, float radius = 1.0f, bool flickerEnabled = true)
    {
        if (!entity.Has<HaloComponent>())
        {
            var halo = new HaloComponent(color, intensity, radius);
            halo.FlickerEnabled = flickerEnabled;
            entity.Set(halo);
        }
        else
        {
            var halo = entity.Get<HaloComponent>();
            halo.Color = color;
            halo.Intensity = intensity;
            halo.Radius = radius;
            halo.IsEnabled = enabled;
            halo.FlickerEnabled = flickerEnabled;
            entity.Set(halo);
        }
    }

    public static Entity CreateTerrain(Vector3 position, Matrix4x4 rotation, Vector3 scale, RenderComponent renderComponent, RenderInstanceComponent renderInstanceComponent, bool initialGeneration)
    {

        Random random = new Random();
        Vector3 newScale = new Vector3(0.52f, 2.5f, 0.52f);
        var physicsShapeKey = "terrainBox";
        var physicsSimulation = PhysicsSimulation.Singleton;
        if (!physicsSimulation.hasShape(physicsShapeKey))
        {
            Box terrainBox = new Box(newScale.X, newScale.Y, newScale.Z);
            physicsSimulation.AddShape(physicsShapeKey, terrainBox);
        }

        Terrain terrainType = Terrain.Normal;

        var spawnChance = random.NextDouble();
        if (spawnChance <= GameConfig.Item.TerrainDropChance)
        {
            terrainType = Terrain.HasItem;
        }


        var entityTerrain = CreateEmptyEntity();

        var vertices = ModelLoader.Singleton.GetVertices(renderComponent.modelName);
        var indices = ModelLoader.Singleton.GetFaceIndices(renderComponent.modelName);

        Mesh mesh = MeshHitboxUtils.CreateMeshCollider(vertices, indices, physicsSimulation._bufferPool);

        TerrainStateMachineComponent terrainStateMachineComponent;
        Vector3 SpawnPosition;



        if (initialGeneration)
        {
            SpawnPosition = new Vector3(position.X, position.Y, position.Z);
            terrainStateMachineComponent = new TerrainStateMachineComponent(TerrainState.Blocked);
            physicsSimulation.AddStaticEntity(entityTerrain, "terrainBox", SpawnPosition, Quaternion.Identity, CollisionLayerMask.Environment, PhysicsObjectType.Terrain);
        }
        else
        {
            MovementComponent movementComponent = new MovementComponent(GameConfig.Player.BaseMovementSpeed);

            SpawnPosition = new Vector3(position.X, position.Y + 50f, position.Z);
            terrainStateMachineComponent = new TerrainStateMachineComponent(TerrainState.Falling);
            physicsSimulation.AddDynamicEntity(entityTerrain, "terrainBox", renderComponent.modelName, SpawnPosition, CollisionLayerMask.Environment, PhysicsObjectType.Terrain);
            entityTerrain.Set(movementComponent);
        }

        if (!physicsSimulation.hasShape("terrainBox"))
        {
            Box terrainBox = new Box(newScale.X, newScale.Y, newScale.Z);
            physicsSimulation.AddShape("terrainBox", mesh);
        }


        TerrainComponent terrainComponent = new TerrainComponent(SpawnPosition, newScale, terrainType);
        var transformComponent = new TransformComponent(SpawnPosition, rotation, newScale);

        entityTerrain.Set(transformComponent);
        entityTerrain.Set(terrainStateMachineComponent);
        entityTerrain.Set(renderInstanceComponent);
        entityTerrain.Set(terrainComponent);



        var renderKey = new RenderKeyComponent();
        renderKey.renderComponent = renderComponent;
        entityTerrain.Set(renderKey);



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