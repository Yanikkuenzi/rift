using BepuPhysics;
using BepuPhysics.Collidables;
using BepuUtilities.Memory;
using System.Numerics;

public class KinematicPhysicsComponent
{
    public BodyReference Body;
    public Simulation Simulation;

    public PhysicsSimulation physicsSimulation;
    public KinematicPhysicsComponent(Simulation simulation, BodyHandle handle)
    {
        Simulation = simulation;
        Body = simulation.Bodies[handle];
    }

      public KinematicPhysicsComponent(PhysicsSimulation simulation, BodyHandle handle)
    {
        physicsSimulation = simulation;
        Body = physicsSimulation.Simulation.Bodies[handle];
    }
}
