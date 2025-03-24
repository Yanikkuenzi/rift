
using BepuPhysics;
using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using Rift;
using Rift.UpdateSystem.Systems;

// Manages all the movement systems. This class ensures that the systems are updated in the correct order.
public class MovementSystemManager
{
    private MovementUpdateSystem _movementUpdateSystem;
    private TransformUpdateSystem _transformUpdateSystem;

    private KinematicBodyPhysicsUpdateSystem _kinematicBodyPhysicsUpdateSystem;
    private DynamicBodyTransformUpdateSystem _dynamicBodyTransformUpdateSystem;
    private DynamicBodyPhysicsUpdateSystem _dynamicBodyPhysicsUpdateSystem;
    private PlayerFSMUpdateSystem _playerFSMUpdateSystem;
    private ColorUpdateSystem _colorUpdateSystem;
    private ForgeSystem _forgeSystem;
    private ItemSystem _itemSystem;
    private PhysicsSimulation _physicsSimulation;
    private AltarSystem _altarSystem;
    private AreaSystem _areaSystem;
    private MapSystem _mapSystem;
    
    public MovementSystemManager(WorldBuilder worldBuilder){
        _physicsSimulation = PhysicsSimulation.Singleton;;
        _movementUpdateSystem = new MovementUpdateSystem();
        _transformUpdateSystem = new TransformUpdateSystem();
        _dynamicBodyPhysicsUpdateSystem = new DynamicBodyPhysicsUpdateSystem(_physicsSimulation);
        _dynamicBodyTransformUpdateSystem = new DynamicBodyTransformUpdateSystem(_physicsSimulation);
        _colorUpdateSystem = new ColorUpdateSystem(_physicsSimulation);
        _playerFSMUpdateSystem = new PlayerFSMUpdateSystem(_physicsSimulation);
        _kinematicBodyPhysicsUpdateSystem = new KinematicBodyPhysicsUpdateSystem(_physicsSimulation);
        _forgeSystem = new ForgeSystem();
        _itemSystem = new ItemSystem();
        _altarSystem = new AltarSystem(_physicsSimulation);
        _areaSystem = new AreaSystem();
        _mapSystem = new MapSystem();

        worldBuilder.AddSystem(_movementUpdateSystem);
        worldBuilder.AddSystem(_transformUpdateSystem);
        worldBuilder.AddSystem(_dynamicBodyPhysicsUpdateSystem);
        worldBuilder.AddSystem(_dynamicBodyTransformUpdateSystem);
        worldBuilder.AddSystem(_colorUpdateSystem);
        worldBuilder.AddSystem(_playerFSMUpdateSystem);
        worldBuilder.AddSystem(_kinematicBodyPhysicsUpdateSystem);
        worldBuilder.AddSystem(_forgeSystem);
        worldBuilder.AddSystem(_itemSystem);
        worldBuilder.AddSystem(_altarSystem);
        worldBuilder.AddSystem(_areaSystem);
        worldBuilder.AddSystem(_mapSystem);
    }

        public void Update(GameTime gameTime)
        {

                float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        // takes user input and gives base velocity
        _playerFSMUpdateSystem.Update(gameTime);
        _movementUpdateSystem.Update(gameTime);
        // add logic to further change the velocity of the character here: 
        // - physics (knockback from bomb)
        // - input dampening
        // - acceleration etc
        _kinematicBodyPhysicsUpdateSystem.Update(gameTime);
        _dynamicBodyPhysicsUpdateSystem.Update(gameTime);

                if (deltaTime > 0)
                {
                        _physicsSimulation.PhysicsSim.Timestep(deltaTime);
                }

        _dynamicBodyTransformUpdateSystem.Update(gameTime);
        _transformUpdateSystem.Update(gameTime);

        _colorUpdateSystem.Update(gameTime);
        _itemSystem.Update(gameTime);
        _forgeSystem.Update(gameTime);
        _mapSystem.Update(gameTime);
        _altarSystem.Update(gameTime);
        _areaSystem.Update(gameTime);

    }
}