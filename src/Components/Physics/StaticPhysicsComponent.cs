using BepuPhysics;
using BepuPhysics.Collidables;
using BepuUtilities.Memory;
using System.Numerics;

public class StaticPhysicsComponent
{
    public StaticReference Body;
    public Simulation Simulation;

    public PhysicsSimulation physicsSimulation;
    public StaticPhysicsComponent(Simulation simulation, StaticHandle handle)
    {
        Simulation = simulation;
        Body = simulation.Statics[handle];
    }

      public StaticPhysicsComponent(PhysicsSimulation simulation, StaticHandle handle)
    {
        physicsSimulation = simulation;
        Body = physicsSimulation.PhysicsSim.Statics[handle];
    }
}
