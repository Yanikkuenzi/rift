using BepuPhysics;
using BepuPhysics.Collidables;
using BepuUtilities.Memory;
using System.Numerics;

public class PhysicsComponent
{
    public BodyReference Body;
    public Simulation Simulation;

    public PhysicsSimulation physicsSimulation;
    public PhysicsComponent(Simulation simulation, BodyHandle handle)
    {
        Simulation = simulation;
        Body = simulation.Bodies[handle];
    }

      public PhysicsComponent(PhysicsSimulation simulation, BodyHandle handle)
    {
        physicsSimulation = simulation;
        Body = physicsSimulation.PhysicsSim.Bodies[handle];
    }
}
