
using BepuPhysics;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using Rift;


// Manages all the movement systems. This class ensures that the systems are updated in the correct order.
public class MovementSystemManager {
    private InputMovementUpdateSystem _inputMovementUpdateSystem;
    private MovementUpdateSystem _movementUpdateSystem;
    private TransformUpdateSystem _transformUpdateSystem;

    private PhysicsUpdateSystem _physicsUpdateSystem;

    private PhysicsSimulation _physicsSimulation;
    public MovementSystemManager(WorldBuilder worldBuilder, PhysicsSimulation physicsSimulation){
        _physicsSimulation = physicsSimulation;
        _inputMovementUpdateSystem = new InputMovementUpdateSystem();
        _movementUpdateSystem = new MovementUpdateSystem();
        _transformUpdateSystem = new TransformUpdateSystem();
        _physicsUpdateSystem = new PhysicsUpdateSystem(_physicsSimulation);

        worldBuilder.AddSystem(_inputMovementUpdateSystem);
        worldBuilder.AddSystem(_movementUpdateSystem);
        worldBuilder.AddSystem(_transformUpdateSystem);
        worldBuilder.AddSystem(_physicsUpdateSystem);
    }

    public void Update(GameTime gameTime){
        // takes user input and gives base velocity
        _inputMovementUpdateSystem.Update(gameTime);

        // add logic to further change the velocity of the character here: 
        // - physics (knockback from bomb)
        // - input dampening
        // - acceleration etc
        
        _physicsUpdateSystem.Update(gameTime);
        // updates position of character based on the velocity of movementcomponent
        //_movementUpdateSystem.Update(gameTime);

        // updates the world matrix (maybe call this in draw instead?)
        //_transformUpdateSystem.Update(gameTime);
    }
}