using System.Collections.Generic;
using BepuPhysics;
using BepuPhysics.Collidables;
using BepuUtilities;
using Rift;
using System.Numerics;
public struct BroadSweepCollector : IBreakableForEach<CollidableReference>
{
    private List<(int entityId, Vector3 distance)> _result;
    private BiDictionary<BodyHandle, int> _kinematicToEntityMap;
    private BiDictionary<BodyHandle, int> _dynamicToEntityMap;
    private BiDictionary<StaticHandle, int> _staticToEntityMap;

    private PhysicsObjectType _targetObjectType;
    private Simulation _simulation;

    private CollidableProperty<PhysicsObjectType> _objectTypes;


    public BroadSweepCollector(
        BiDictionary<BodyHandle, int> kinematicToEntityMap,
        BiDictionary<BodyHandle, int> dynamicToEntityMap,
        BiDictionary<StaticHandle, int> staticToEntityMap,
        List<(int entityId, Vector3 distance)> result,
        Simulation simulation,
        CollidableProperty<PhysicsObjectType> physicsObjectTypes,
        PhysicsObjectType targetObjectType = PhysicsObjectType.All)
    {
        _kinematicToEntityMap = kinematicToEntityMap;
        _dynamicToEntityMap = dynamicToEntityMap;
        _staticToEntityMap = staticToEntityMap;
        _result = result;
        _simulation = simulation;
        _objectTypes = physicsObjectTypes;
        _targetObjectType = targetObjectType;
    }

    public bool LoopBody(CollidableReference collidable)
    {
        int entityId;
        Vector3 entityPos;
        bool isAll = _targetObjectType == PhysicsObjectType.All;

        if (!isAll && _objectTypes[collidable] != _targetObjectType)
            return true;



        if (collidable.Mobility == CollidableMobility.Static)
        {
            if (_staticToEntityMap.TryGetByKey(collidable.StaticHandle, out entityId))
            {
                entityPos = _simulation.Statics[collidable.StaticHandle].Pose.Position;
            }
            else return true;
        }
        else if (collidable.Mobility == CollidableMobility.Kinematic)
        {
            if (_kinematicToEntityMap.TryGetByKey(collidable.BodyHandle, out entityId))
            {
                entityPos = _simulation.Bodies[collidable.BodyHandle].Pose.Position;
            }
            else return true;
        }
        else if (collidable.Mobility == CollidableMobility.Dynamic)
        {
            if (_dynamicToEntityMap.TryGetByKey(collidable.BodyHandle, out entityId))
            {
                entityPos = _simulation.Bodies[collidable.BodyHandle].Pose.Position;
            }
            else return true;
        }
        else return true;

        // Store entity with its distance
        _result.Add((entityId, entityPos));

        return true; // Continue searching
    }
}

