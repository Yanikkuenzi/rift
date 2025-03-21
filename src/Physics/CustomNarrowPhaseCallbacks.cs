using System.ComponentModel;
using BepuPhysics;
using BepuPhysics.Collidables;
using BepuPhysics.CollisionDetection;
using BepuPhysics.Constraints;
using BepuUtilities.Memory;

namespace Rift.Physics;

public struct CustomNarrowPhaseCallbacks : INarrowPhaseCallbacks
{
    private CollidableProperty<bool> _isSensor;

    public CustomNarrowPhaseCallbacks(CollidableProperty<bool> isSensor){
        _isSensor = isSensor;
    }
    public void Initialize(Simulation simulation, BufferPool bufferPool, int initialCapacity) { }

    public void Initialize(Simulation simulation)
    {
         _isSensor.Initialize(simulation);
    }

    // Allow Collision Detection Between all objects
    public bool AllowContactGeneration(int workerIndex, CollidablePair pair, int childIndexA, int childIndexB)
    {
        return !_isSensor[pair.A] && !_isSensor[pair.B];
    }

    public bool AllowContactGeneration(int workerIndex, CollidableReference a, CollidableReference b, ref float speculativeMargin)
    {
        return !_isSensor[a] && !_isSensor[b];
    }

    public bool ConfigureContactManifold(int workerIndex, CollidablePair pair, int childIndexA, int childIndexB, ref ConvexContactManifold manifold)
    {
        return true;
    }

    public bool ConfigureContactManifold<TManifold>(int workerIndex, CollidablePair pair, ref TManifold manifold, out PairMaterialProperties pairMaterial) where TManifold : unmanaged, IContactManifold<TManifold>
    {
        pairMaterial = new PairMaterialProperties
        {
            FrictionCoefficient = 0.5f,
            MaximumRecoveryVelocity = 2f,
            SpringSettings = new SpringSettings(30, 1)
        };
        return true;
    }
    
    public void Dispose()
    {
        throw new System.NotImplementedException();
    }
}
