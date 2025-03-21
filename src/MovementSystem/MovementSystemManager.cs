
using BepuPhysics;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using Rift;


// Manages all the movement systems. This class ensures that the systems are updated in the correct order.
public class MovementSystemManager {
    private InputMovementUpdateSystem _inputMovementUpdateSystem;
    private MovementUpdateSystem _movementUpdateSystem;
    private TransformUpdateSystem _transformUpdateSystem;

    private DynamicBodyTransformUpdateSystem _dynamicBodyTransformUpdateSystem;
    private DynamicBodyPhysicsUpdateSystem _dynamicBodyPhysicsUpdateSystem;

    private ColorUpdateSystem _colorUpdateSystem;

    private PhysicsSimulation _physicsSimulation;
    public MovementSystemManager(WorldBuilder worldBuilder, PhysicsSimulation physicsSimulation){
        _physicsSimulation = physicsSimulation;
        _inputMovementUpdateSystem = new InputMovementUpdateSystem();
        _movementUpdateSystem = new MovementUpdateSystem();
        _transformUpdateSystem = new TransformUpdateSystem();
        _dynamicBodyPhysicsUpdateSystem = new DynamicBodyPhysicsUpdateSystem(_physicsSimulation);
        _dynamicBodyTransformUpdateSystem = new DynamicBodyTransformUpdateSystem(physicsSimulation);
        _colorUpdateSystem = new ColorUpdateSystem(physicsSimulation);
        worldBuilder.AddSystem(_inputMovementUpdateSystem);
        worldBuilder.AddSystem(_movementUpdateSystem);
        worldBuilder.AddSystem(_transformUpdateSystem);
        worldBuilder.AddSystem(_dynamicBodyPhysicsUpdateSystem);
        worldBuilder.AddSystem(_dynamicBodyTransformUpdateSystem);
        worldBuilder.AddSystem(_colorUpdateSystem);
    }

    public void Update(GameTime gameTime){

        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        // takes user input and gives base velocity
        _inputMovementUpdateSystem.Update(gameTime);

        // add logic to further change the velocity of the character here: 
        // - physics (knockback from bomb)
        // - input dampening
        // - acceleration etc
        
        _dynamicBodyPhysicsUpdateSystem.Update(gameTime);

        if (deltaTime > 0){
            _physicsSimulation.PhysicsSim.Timestep(deltaTime);
        }


        _dynamicBodyTransformUpdateSystem.Update(gameTime);

        _colorUpdateSystem.Update(gameTime);
    }
}