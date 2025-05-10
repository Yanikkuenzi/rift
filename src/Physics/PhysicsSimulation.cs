using System.Collections.Generic;
using BepuPhysics;
using Rift.Physics;
using System.Numerics;
using BepuUtilities.Memory;
using BepuPhysics.Collidables;
using System;
using BepuUtilities;
using System.Linq;
using Rift;
using System.Reflection.Metadata;
using System.CodeDom.Compiler;
using System.Windows.Forms.Design;
using DefaultEcs;
using Rift.Config;
using Rift.Loaders;

public class PhysicsSimulation
{


    private static PhysicsSimulation _instance;

    public static PhysicsSimulation Singleton
    {
        get
        {
            if (_instance == null)
            {
                throw new System.Exception("PhysicsSimulation not Initialized");
            }
            return _instance;
        }
    }


    public static void Initialize()
    {
        if (_instance != null)
        {
            throw new InvalidOperationException("AssetLoader Is already Initialized");
        }
        _instance = new PhysicsSimulation();
        _instance.InitalizeInternal();
    }

    private void InitalizeInternal()
    {
    }
    public Simulation PhysicsSim;
    public BufferPool _bufferPool;

    private CustomPoseIntegratorCallbacks _customPoseIntegratorCallbacks;
    private CustomNarrowPhaseCallbacks _customNarrowPhaseCallbacks;


    private BiDictionary<BodyHandle, Entity> _kinematicBodyToEntityMap = new BiDictionary<BodyHandle, Entity>();
    private BiDictionary<BodyHandle, Entity> _dynamicBodyToEntityMap = new BiDictionary<BodyHandle, Entity>();
    private BiDictionary<StaticHandle, Entity> _staticBodyToEntityMap = new BiDictionary<StaticHandle, Entity>();
    private Dictionary<string, TypedIndex> _shapeIndexCache = new Dictionary<string, TypedIndex>();


    public CollidableProperty<PhysicsObjectType> PhysicsObjectTypes;
    public CollidableProperty<CollisionLayerMask> LayerMask;



    // private World _world;
    private PhysicsSimulation()
    {


        PhysicsObjectTypes = new CollidableProperty<PhysicsObjectType>();
        LayerMask = new CollidableProperty<CollisionLayerMask>();

        _customNarrowPhaseCallbacks = new CustomNarrowPhaseCallbacks(LayerMask, PhysicsObjectTypes);
        _customPoseIntegratorCallbacks = new CustomPoseIntegratorCallbacks(new Vector3(0.0f, -GameConfig.Gravity, 0.0f), PhysicsObjectTypes);
        _bufferPool = new BufferPool();

        PhysicsSim = Simulation.Create(
            _bufferPool,
            _customNarrowPhaseCallbacks,
            _customPoseIntegratorCallbacks,
            new SolveDescription(8, 1) // Number of solver iterations
        );

        LayerMask.Initialize(PhysicsSim);
        PhysicsObjectTypes.Initialize(PhysicsSim);
    }

    public void AddShape<T>(string key, T shape) where T : unmanaged, IShape
    {
        _shapeIndexCache[key] = PhysicsSim.Shapes.Add(shape);
    }


    public void AddDynamicEntity(Entity entity, string shapeKey, string modelName, Vector3 startPosition, CollisionLayerMask layerMask = CollisionLayerMask.None, PhysicsObjectType objectType = PhysicsObjectType.None)
    {
        if (!_shapeIndexCache.TryGetValue(shapeKey, out TypedIndex shapeIndex))
        {
            throw new Exception($"Shape '{shapeKey}' not found in cache!");
        }

        var vertices = ModelLoader.Singleton.GetVertices(modelName);
        var hull = MeshHitboxUtils.CreateConvexHull(vertices, _bufferPool, out var center);
        var newShapeIndex = PhysicsSim.Shapes.Add(hull);


        var CollidableDescriptionValue = 1f;
        var inverseMass = 1.0f;
        if (shapeKey == "bomb")
        {
            CollidableDescriptionValue = 5f; // Because bombs can be fast, we need to set a higher value for the collision detection.
            inverseMass = 1.0f / 1f; // Bombs are lighter than the player, so we need to set a lower value for the mass.
        }
        else if (shapeKey == "character")
        {
            CollidableDescriptionValue = 1f; // Because the player is slow, we need to set a lower value for the collision detection.
            inverseMass = 1.0f / 1f; // The player is heavier than the bombs, so we need to set a higher value for the mass.
        }
        // Create a dynamic body using the preloaded shape

        /*BodyDescription bodyDescription = BodyDescription.CreateDynamic(
          startPosition,
          hull.ComputeInertia(mass: 1.0f), // Mass settings
          new CollidableDescription(newShapeIndex, CollidableDescriptionValue),
          new BodyActivityDescription(0.01f)
      );*/

        BodyDescription bodyDescription = BodyDescription.CreateDynamic(
            startPosition,
            new BodyInertia { InverseMass = inverseMass }, // Mass settings
            new CollidableDescription(shapeIndex, CollidableDescriptionValue),
            new BodyActivityDescription(0.01f)
        );

        BodyHandle handle = PhysicsSim.Bodies.Add(bodyDescription);
        _dynamicBodyToEntityMap.Add(handle, entity);

        PhysicsObjectTypes[handle] = objectType;
        LayerMask[handle] = layerMask;

        DynamicPhysicsComponent component = new DynamicPhysicsComponent(this, handle);
        entity.Set(component);

    }

    public void AddKinematicEntity(Entity entity, string shapeKey, Vector3 startPosition, CollisionLayerMask layerMask = CollisionLayerMask.None, PhysicsObjectType objectType = PhysicsObjectType.None)
    {
        if (!_shapeIndexCache.TryGetValue(shapeKey, out TypedIndex shapeIndex))
        {
            throw new Exception($"Shape '{shapeKey}' not found in cache!");
        }

        BodyDescription bodyDescription = BodyDescription.CreateKinematic(
           startPosition,
           new CollidableDescription(shapeIndex, 0.01f),
           new BodyActivityDescription(0.01f)
       );

        BodyHandle handle = PhysicsSim.Bodies.Add(bodyDescription);
        _kinematicBodyToEntityMap.Add(handle, entity);

        PhysicsObjectTypes[handle] = objectType;
        LayerMask[handle] = layerMask;

        KinematicPhysicsComponent component = new KinematicPhysicsComponent(this, handle);
        entity.Set(component);
    }

    public StaticHandle AddStaticEntity(Entity entity, string shapeKey, Vector3 startPosition, Quaternion startRotation, CollisionLayerMask layerMask = CollisionLayerMask.None, PhysicsObjectType objectType = PhysicsObjectType.None)

    {
        if (!_shapeIndexCache.TryGetValue(shapeKey, out TypedIndex shapeIndex))
        {
            throw new Exception($"Shape '{shapeKey}' not found in cache!");
        }

        StaticDescription staticBodyDescription = new StaticDescription(
            startPosition,
            startRotation,
            shapeIndex
        );

        StaticHandle handle = PhysicsSim.Statics.Add(staticBodyDescription);

        _staticBodyToEntityMap.Add(handle, entity);

        PhysicsObjectTypes[handle] = objectType;
        LayerMask[handle] = layerMask;

        StaticPhysicsComponent component = new StaticPhysicsComponent(this, handle);
        entity.Set(component);
        return handle;

    }

    // This method also adds a static entity, but hitbox is a mesh, not a box.
    public StaticHandle AddStaticMeshEntity(Entity entity, string shapeKey, string modelName, Vector3 startPosition, Quaternion startRotation, CollisionLayerMask layerMask = CollisionLayerMask.None, PhysicsObjectType objectType = PhysicsObjectType.None)
    {

        var vertices = ModelLoader.Singleton.GetVertices(modelName);
        var indices = ModelLoader.Singleton.GetFaceIndices(modelName);

        Mesh meshCollider = MeshHitboxUtils.CreateMeshCollider(vertices, indices, _bufferPool);

        // this will be moved, currently testing with alter hitbox
        if (!_shapeIndexCache.TryGetValue(shapeKey, out TypedIndex shapeIndex))
        {
            AddShape(shapeKey, meshCollider);
        }

        shapeIndex = _shapeIndexCache[shapeKey];

        Logger.Aimen("Hitbox").Information($"Shape '{shapeIndex}' found in cache!");

        StaticDescription staticBodyDescription = new StaticDescription(
            startPosition,
            startRotation,
            shapeIndex
        );

        StaticHandle handle = PhysicsSim.Statics.Add(staticBodyDescription);

        _staticBodyToEntityMap.Add(handle, entity);

        PhysicsObjectTypes[handle] = objectType;
        LayerMask[handle] = layerMask;

        StaticPhysicsComponent component = new StaticPhysicsComponent(this, handle);
        entity.Set(component);
        return handle;
    }

    public void RemoveCollisionLayer(StaticHandle reference, CollisionLayerMask toRemove)
    {
        CollisionLayerMask original = LayerMask[reference];
        CollisionLayerMask newMask = original & ~toRemove;
        LayerMask[reference] = newMask;
    }
    public void AddCollisionLayer(StaticHandle reference, CollisionLayerMask toAdd)
    {

        CollisionLayerMask original = LayerMask[reference];
        CollisionLayerMask newMask = original | toAdd;
        LayerMask[reference] = newMask;
    }


    public bool RemoveKinematicPhysicsEntity(BodyHandle handle)
    {
        PhysicsSim.Bodies.Remove(handle);
        bool result = _kinematicBodyToEntityMap.RemoveByKey(handle);
        return result;
    }

    public bool RemoveDynamicPhysicsEntity(BodyHandle handle)
    {
        PhysicsSim.Bodies.Remove(handle);
        bool result = _dynamicBodyToEntityMap.RemoveByKey(handle);
        return result;
    }

    public bool RemoveStaticPhysicsEntity(StaticHandle handle)
    {
        PhysicsSim.Statics.Remove(handle);
        bool result = _staticBodyToEntityMap.RemoveByKey(handle);
        return result;
    }

    public bool RemoveKinematicPhysicsEntity(Entity entity)
    {
        if (!_kinematicBodyToEntityMap.TryGetByValue(entity, out BodyHandle handle)) return false;
        if (PhysicsSim.Bodies.BodyExists(handle))
        {
            PhysicsSim.Bodies.Remove(handle);
            entity.Remove<KinematicPhysicsComponent>();
        }
        bool result = _kinematicBodyToEntityMap.RemoveByKey(handle);
        return result;
    }

    public bool RemoveDynamicPhysicsEntity(Entity entity)
    {
        if (!_dynamicBodyToEntityMap.TryGetByValue(entity, out BodyHandle handle)) return false;
        if (PhysicsSim.Bodies.BodyExists(handle))
        {
            PhysicsSim.Bodies.Remove(handle);
            entity.Remove<DynamicPhysicsComponent>();
        }

        bool result = _dynamicBodyToEntityMap.RemoveByKey(handle);
        return result;
    }

    public bool RemoveStaticPhysicsEntity(Entity entity)
    {
        if (!_staticBodyToEntityMap.TryGetByValue(entity, out StaticHandle handle)) return false;
        entity.Remove<StaticPhysicsComponent>();

        if (PhysicsSim.Statics.StaticExists(handle))
        {
            PhysicsSim.Statics.Remove(handle);
            entity.Remove<StaticPhysicsComponent>();
        }
        bool result = _staticBodyToEntityMap.RemoveByKey(handle);
        return result;
    }

    public List<(Entity entity, Vector3 position)> GetAllNearbyEntitiesBBox(Vector3 position, float radius, PhysicsObjectType targetType = PhysicsObjectType.All)
    {
        List<(Entity entity, Vector3 position)> result = new();

        BoundingBox searchBounds = new BoundingBox(
            position - new Vector3(radius),
            position + new Vector3(radius)
        );
        var collector = new BroadSweepCollector(_kinematicBodyToEntityMap, _dynamicBodyToEntityMap, _staticBodyToEntityMap, result, PhysicsSim, PhysicsObjectTypes, targetType);
        PhysicsSim.BroadPhase.GetOverlaps(searchBounds, ref collector);

        return result.OrderBy(tuple => Vector3.DistanceSquared(position, tuple.position)).ToList();
    }


    public List<(Entity entity, Vector3 position)> GetAllNearbyEntitiesSphere(Vector3 position, float radius, PhysicsObjectType targetType = PhysicsObjectType.All)
    {
        return GetAllNearbyEntitiesBBox(position, radius, targetType)
            .Where(tuple => Vector3.DistanceSquared(position, tuple.position) < radius * radius)
            .ToList();
    }

    public bool hasShape(string key)
    {
        return _shapeIndexCache.ContainsKey(key);
    }

    /*  public BoundingBox ComputeAABBFromMesh(Model model)
     {
         Vector3 min = new Vector3(float.MaxValue);
         Vector3 max = new Vector3(float.MinValue);

         foreach (ModelMesh mesh in model.Meshes)
         {
             foreach (ModelMeshPart part in mesh.MeshParts)
             {
                 VertexPositionNormalTexture[] vertices = new VertexPositionNormalTexture[part.NumVertices];
                 part.VertexBuffer.GetData(vertices);

                 foreach (var vertex in vertices)
                 {
                     min = Vector3.Min(min, vertex.Position);
                     max = Vector3.Max(max, vertex.Position);
                 }
             }
         }

         return new BoundingBox(min, max);
     } */

}