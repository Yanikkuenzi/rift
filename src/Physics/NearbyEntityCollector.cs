using System.Collections.Generic;
using BepuPhysics;
using BepuPhysics.Collidables;
using BepuUtilities;
using Rift;
using System.Numerics;
using DefaultEcs;
public struct NearbyEntityCollector : IBreakableForEach<CollidableReference>
{
    private List<(Entity entityId, Vector3 distance)> _result;
    private BiDictionary<BodyHandle, Entity> _kinematicToEntityMap;
    private BiDictionary<BodyHandle, Entity> _dynamicToEntityMap;
    private BiDictionary<StaticHandle, Entity> _staticToEntityMap;
    private Simulation _simulation;

    public NearbyEntityCollector(
        BiDictionary<BodyHandle, Entity> kinematicToEntityMap,
        BiDictionary<BodyHandle, Entity> dynamicToEntityMap,
        BiDictionary<StaticHandle, Entity> staticToEntityMap,
        List<(Entity entityId, Vector3 distance)> result,
        Simulation simulation)
    {
        _kinematicToEntityMap = kinematicToEntityMap;
        _dynamicToEntityMap = dynamicToEntityMap;
        _staticToEntityMap = staticToEntityMap;
        _result = result;
        _simulation = simulation;
    }

    public bool LoopBody(CollidableReference collidable)
    {
        Entity entityId;
        Vector3 entityPos;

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

