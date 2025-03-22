using BepuPhysics;
using BepuPhysics.Collidables;
using BepuUtilities.Memory;
using System.Numerics;

public class DynamicPhysicsComponent
{
    public BodyReference Body;
    public Simulation Simulation;

    public PhysicsSimulation physicsSimulation;
    public DynamicPhysicsComponent(Simulation simulation, BodyHandle handle)
    {
        Simulation = simulation;
        Body = simulation.Bodies[handle];
    }

      public DynamicPhysicsComponent(PhysicsSimulation simulation, BodyHandle handle)
    {
        physicsSimulation = simulation;
        Body = physicsSimulation.PhysicsSim.Bodies[handle];
    }
}
