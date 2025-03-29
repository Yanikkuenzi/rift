using System.Collections.Generic;
using BepuPhysics;
using MonoGame.Extended.ECS;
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

public class PhysicsSimulation
{


    private static PhysicsSimulation _instance;

    public static PhysicsSimulation Singleton{
        get{
            if (_instance == null){
                throw new System.Exception("PhysicsSimulation not Initialized");
            }
            return _instance;
        }
    }


    public static void Initialize(){
        if (_instance != null){
            throw new InvalidOperationException("AssetLoader Is already Initialized");
        }
        _instance = new PhysicsSimulation();
        _instance.InitalizeInternal();
    }

    private void InitalizeInternal(){
    }
    public Simulation PhysicsSim;
    private BufferPool _bufferPool;

    private CustomPoseIntegratorCallbacks _customPoseIntegratorCallbacks;
    private CustomNarrowPhaseCallbacks _customNarrowPhaseCallbacks;


    private BiDictionary<BodyHandle, int> _kinematicBodyToEntityMap = new BiDictionary<BodyHandle, int>();
    private BiDictionary<BodyHandle, int> _dynamicBodyToEntityMap = new BiDictionary<BodyHandle, int>();
    private BiDictionary<StaticHandle, int> _staticBodyToEntityMap = new BiDictionary<StaticHandle, int>();
    private Dictionary<string, TypedIndex> _shapeIndexCache = new Dictionary<string, TypedIndex>();


    public CollidableProperty<PhysicsObjectType> PhysicsObjectTypes;
    public CollidableProperty<CollisionLayerMask> LayerMask;



    // private World _world;
    private PhysicsSimulation(){


        PhysicsObjectTypes = new CollidableProperty<PhysicsObjectType>();
        LayerMask = new CollidableProperty<CollisionLayerMask>();

        _customNarrowPhaseCallbacks = new CustomNarrowPhaseCallbacks(LayerMask);
        _customPoseIntegratorCallbacks = new CustomPoseIntegratorCallbacks(new Vector3(0.0f, -9.81f, 0.0f));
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


    public void AddDynamicEntity(Entity entity, string shapeKey, Vector3 startPosition, CollisionLayerMask layerMask = CollisionLayerMask.None, PhysicsObjectType objectType = PhysicsObjectType.None)
    {
        if (!_shapeIndexCache.TryGetValue(shapeKey, out TypedIndex shapeIndex))
        {
            throw new Exception($"Shape '{shapeKey}' not found in cache!");
        }

        // Create a dynamic body using the preloaded shape
        BodyDescription bodyDescription = BodyDescription.CreateDynamic(
            startPosition,
            new BodyInertia { InverseMass = 1.0f }, // Mass settings
            new CollidableDescription(shapeIndex, 0.01f),
            new BodyActivityDescription(0.01f)
        );

        BodyHandle handle = PhysicsSim.Bodies.Add(bodyDescription);
        _dynamicBodyToEntityMap.Add(handle, entity.Id);

        PhysicsObjectTypes[handle] = objectType;
        LayerMask[handle] = layerMask;

        DynamicPhysicsComponent component = new DynamicPhysicsComponent(this, handle);
        entity.Attach(component);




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

        _kinematicBodyToEntityMap.Add(handle, entity.Id);

        PhysicsObjectTypes[handle] = objectType;
        LayerMask[handle] = layerMask;

        KinematicPhysicsComponent component = new KinematicPhysicsComponent(this, handle);
        entity.Attach(component);
    }

    public void AddStaticEntity(Entity entity, string shapeKey, Vector3 startPosition, Quaternion startRotation, CollisionLayerMask layerMask = CollisionLayerMask.None, PhysicsObjectType objectType = PhysicsObjectType.None)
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

        _staticBodyToEntityMap.Add(handle, entity.Id);

        PhysicsObjectTypes[handle] = objectType;
        LayerMask[handle] = layerMask;


        StaticPhysicsComponent component = new StaticPhysicsComponent(this, handle);
        entity.Attach(component);

    }

    public void RemoveCollisionLayer(CollidableReference reference, CollisionLayerMask toRemove){
        CollisionLayerMask original = LayerMask[reference];
        CollisionLayerMask newMask = original & ~toRemove;
        LayerMask[reference] = newMask;
    }
    public void AddCollisionLayer(CollidableReference reference, CollisionLayerMask toAdd){
        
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

    public bool RemoveKinematicPhysicsEntity(int entityId)
    {
        if (!_kinematicBodyToEntityMap.TryGetByValue(entityId, out BodyHandle handle)) return false;
        PhysicsSim.Bodies.Remove(handle);
        bool result = _kinematicBodyToEntityMap.RemoveByKey(handle);
        return result;
    }

    public bool RemoveDynamicPhysicsEntity(int entityId)
    {
        if (!_dynamicBodyToEntityMap.TryGetByValue(entityId, out BodyHandle handle)) return false;
        PhysicsSim.Bodies.Remove(handle);
        bool result = _dynamicBodyToEntityMap.RemoveByKey(handle);
        return result;
    }

    public bool RemoveStaticPhysicsEntity(int entityId)
    {
        if (!_staticBodyToEntityMap.TryGetByValue(entityId, out StaticHandle handle)) return false;
        PhysicsSim.Statics.Remove(handle);
        bool result = _staticBodyToEntityMap.RemoveByKey(handle);
        return result;
    }

    // public bool DestroyKinematicsPhysicsEntity(BodyHandle handle){
    //     if (!_kinematicBodyToEntityMap.TryGetByKey(handle, out int entityId)) return false;
    //     _world.DestroyEntity(entityId);

    //     return RemoveKinematicPhysicsEntity(handle);
    // }



    // public bool DestroyDynamicPhysicsEntity(BodyHandle handle){
    //     if (!_dynamicBodyToEntityMap.TryGetByKey(handle, out int entityId)) return false;
    //     _world.DestroyEntity(entityId);
    //     return RemoveDynamicPhysicsEntity(handle);
    // }


    //  public bool DestroyStaticPhysicsEntity(StaticHandle handle){
    //     if (!_staticBodyToEntityMap.TryGetByKey(handle, out int entityId)) return false;
    //     _world.DestroyEntity(entityId);
    //     return RemoveStaticPhysicsEntity(handle);
    // }

    public List<(int entityId, Vector3 position)> GetAllNearbyEntitiesBBox(Vector3 position, float radius, PhysicsObjectType targetType = PhysicsObjectType.All)
    {
        List<(int entityId, Vector3 position)> result = new();

        BoundingBox searchBounds = new BoundingBox(
            position - new Vector3(radius),
            position + new Vector3(radius)
        );

        var collector = new BroadSweepCollector(_kinematicBodyToEntityMap, _dynamicBodyToEntityMap, _staticBodyToEntityMap, result, PhysicsSim, PhysicsObjectTypes, targetType);
        PhysicsSim.BroadPhase.GetOverlaps(searchBounds, ref collector);

        return result.OrderBy(tuple => Vector3.DistanceSquared(position, tuple.position)).ToList();
    }


    public List<(int entityId, Vector3 position)> GetAllNearbyEntitiesSphere(Vector3 position, float radius, PhysicsObjectType targetType = PhysicsObjectType.All)
    {
        return GetAllNearbyEntitiesBBox(position, radius, targetType)
            .Where(tuple => Vector3.DistanceSquared(position, tuple.position) < radius * radius)
            .ToList();
    }

    public bool hasShape(string key)
    {
        return _shapeIndexCache.ContainsKey(key);
    }

    // public List<(int entityId, Vector3 position)> GetEntitiesInCone(Vector3 position, Vector3 forward, float coneAngle, float maxDistance)
    // {

    //     List<(int entityId, Vector3 position)> visibleEntities = GetAllNearbyEntitiesBBox(position, maxDistance);

    //     float cosConeAngle = MathF.Cos(coneAngle);

    //     return visibleEntities
    //         .Where(tuple =>
    //         {
    //             Vector3 entityPos = tuple.position;
    //             Vector3 toEntity = Vector3.Normalize(entityPos - position);
    //             float dot = Vector3.Dot(forward, toEntity); // Check if inside cone

    //             return dot >= cosConeAngle; // Entity is within cone
    //         })
    //         .OrderBy(tuple => Vector3.DistanceSquared(position, tuple.position)) // Sort by closest
    //         .ToList();
    // }


}