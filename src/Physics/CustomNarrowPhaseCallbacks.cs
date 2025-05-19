using System.ComponentModel;
using BepuPhysics;
using BepuPhysics.Collidables;
using BepuPhysics.CollisionDetection;
using BepuPhysics.Constraints;
using BepuUtilities.Memory;

namespace Rift.Physics;

public struct CustomNarrowPhaseCallbacks : INarrowPhaseCallbacks
{
    private CollidableProperty<CollisionLayerMask> _layerMask;
    public CollidableProperty<PhysicsObjectType> _physicsObjectTypes;

    public CustomNarrowPhaseCallbacks(CollidableProperty<CollisionLayerMask> layerMask, CollidableProperty<PhysicsObjectType> physicsObjectTypes)
    {
        _layerMask = layerMask;
        _physicsObjectTypes = physicsObjectTypes;
    }

    public void Initialize(Simulation simulation, BufferPool bufferPool, int initialCapacity) { }

    public void Initialize(Simulation simulation)
    {
    }

    public bool AllowContactGeneration(int workerIndex, CollidablePair pair, int childIndexA, int childIndexB)
    {

        CollisionLayerMask maskA = _layerMask[pair.A];
        CollisionLayerMask maskB = _layerMask[pair.B];

        // Determine if either object is a sensor
        bool isSensorA = (maskA & CollisionLayerMask.Sensor) != 0;
        bool isSensorB = (maskB & CollisionLayerMask.Sensor) != 0;

        // Determine if these layers are allowed to interact
        bool Interacting = (maskA & maskB) != CollisionLayerMask.None;

        // Two sensors never interact, Only object <--> sensor
        return !(isSensorA && isSensorB) && Interacting;
    }

    public bool AllowContactGeneration(int workerIndex, CollidableReference a, CollidableReference b, ref float speculativeMargin)
    {

        CollisionLayerMask maskA = _layerMask[a];
        CollisionLayerMask maskB = _layerMask[b];

        // Determine if either object is a sensor
        bool isSensorA = (maskA & CollisionLayerMask.Sensor) != 0;
        bool isSensorB = (maskB & CollisionLayerMask.Sensor) != 0;

        // Determine if these layers are allowed to interact
        bool Interacting = (maskA & maskB) != CollisionLayerMask.None;

        // Two sensors never interact, Only object <--> sensor
        return !(isSensorA && isSensorB) && Interacting;
    }

    public bool ConfigureContactManifold(int workerIndex, CollidablePair pair, int childIndexA, int childIndexB, ref ConvexContactManifold manifold)
    {
        //Logger.Aimen("Physics").Information("First Func");
        return true;
    }

    public bool ConfigureContactManifold<TManifold>(int workerIndex, CollidablePair pair, ref TManifold manifold, out PairMaterialProperties pairMaterial) where TManifold : unmanaged, IContactManifold<TManifold>
    {

        CollisionLayerMask maskA = _layerMask[pair.A];
        CollisionLayerMask maskB = _layerMask[pair.B];

        PhysicsObjectType typeA = _physicsObjectTypes[pair.A];
        PhysicsObjectType typeB = _physicsObjectTypes[pair.B];

        bool isSensorA = (maskA & CollisionLayerMask.Sensor) != 0;
        bool isSensorB = (maskB & CollisionLayerMask.Sensor) != 0;

        // No physics when interacting witth sensors
        if (isSensorA || isSensorB)
        {
            // Allow detection, but prevent physics response
            pairMaterial = new PairMaterialProperties
            {
                FrictionCoefficient = 0,
                MaximumRecoveryVelocity = 0,
                SpringSettings = new SpringSettings(0, 0)
            };
            return true;

        }
        else if (typeA == PhysicsObjectType.Bomb || typeB == PhysicsObjectType.Bomb)
        {
            // Make bombs bounce and not slide
            //Logger.Aimen("Physics").Information("BOMB FRICTION");
            pairMaterial = new PairMaterialProperties
            {
                FrictionCoefficient = 20f,
                MaximumRecoveryVelocity = 10f,
                SpringSettings = new SpringSettings(30, 1)
            };
            return true;
        }
        else if (typeA == PhysicsObjectType.Character || typeB == PhysicsObjectType.Character)
        {
            //Logger.Aimen("Physics").Information("CHARACTER FRICTION");
            // Collision for Player
            pairMaterial = new PairMaterialProperties
            {
                FrictionCoefficient = 0.001f,
                MaximumRecoveryVelocity = 10f,
                SpringSettings = new SpringSettings(30, 1)
            };
        }
        else if ((typeA == PhysicsObjectType.Terrain && typeB != PhysicsObjectType.Terrain) || (typeB == PhysicsObjectType.Terrain && typeA != PhysicsObjectType.Terrain))
        {
            // Collision for Player
            pairMaterial = new PairMaterialProperties
            {
                FrictionCoefficient = 0.001f,
                MaximumRecoveryVelocity = 0f,
                SpringSettings = new SpringSettings(30, 2)
            };
        }
        else if (typeA == PhysicsObjectType.Terrain && typeB == PhysicsObjectType.Terrain)
        {
            pairMaterial = default;
            return false;
        }
        else
        {
            //Logger.Aimen("Physics").Information("DEFAULT FRICTION");
            // Default material properties for other collisions
            pairMaterial = new PairMaterialProperties
            {
                FrictionCoefficient = 0.5f,
                MaximumRecoveryVelocity = 10f,
                SpringSettings = new SpringSettings(30, 1)
            };
        }

        return true;
    }

    public void Dispose()
    {
        throw new System.NotImplementedException();
    }
}
