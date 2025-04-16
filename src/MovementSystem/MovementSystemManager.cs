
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
    // private ColorUpdateSystem _colorUpdateSystem;
    private ForgeSystem _forgeSystem;
    private ItemSystem _itemSystem;
    private AltarSystem _altarSystem;
    private AreaSystem _areaSystem;
    private MapSystem _mapSystem;

    private NodeAnimationUpdateSystem _nodeAnimationUpdateSystem;
    private BombSystem _bombSystem;
    private ParticleSystem _particleSystem;
    private ParticleSystemSystem _particleSystemSystem;
    private RiverSystem _riverSystem;
    
    public MovementSystemManager(WorldBuilder worldBuilder){
        _movementUpdateSystem = new MovementUpdateSystem();
        _transformUpdateSystem = new TransformUpdateSystem();
        _dynamicBodyPhysicsUpdateSystem = new DynamicBodyPhysicsUpdateSystem();
        _dynamicBodyTransformUpdateSystem = new DynamicBodyTransformUpdateSystem();
        // _colorUpdateSystem = new ColorUpdateSystem();
        _playerFSMUpdateSystem = new PlayerFSMUpdateSystem();
        _kinematicBodyPhysicsUpdateSystem = new KinematicBodyPhysicsUpdateSystem();
        _forgeSystem = new ForgeSystem();
        _itemSystem = new ItemSystem();
        _altarSystem = new AltarSystem();
        _areaSystem = new AreaSystem();
        _mapSystem = new MapSystem();
        _bombSystem = new BombSystem();
        _riverSystem = new RiverSystem();
        _nodeAnimationUpdateSystem = new NodeAnimationUpdateSystem();
        // _particleSystemSystem = new ParticleSystemSystem();
        // _particleSystem = new ParticleSystem();

        worldBuilder.AddSystem(_movementUpdateSystem);
        worldBuilder.AddSystem(_transformUpdateSystem);
        worldBuilder.AddSystem(_dynamicBodyPhysicsUpdateSystem);
        worldBuilder.AddSystem(_dynamicBodyTransformUpdateSystem);
        // worldBuilder.AddSystem(_colorUpdateSystem);
        worldBuilder.AddSystem(_playerFSMUpdateSystem);
        worldBuilder.AddSystem(_kinematicBodyPhysicsUpdateSystem);
        worldBuilder.AddSystem(_forgeSystem);
        worldBuilder.AddSystem(_itemSystem);
        worldBuilder.AddSystem(_altarSystem);
        worldBuilder.AddSystem(_areaSystem);
        worldBuilder.AddSystem(_mapSystem);
        worldBuilder.AddSystem(_bombSystem);
        worldBuilder.AddSystem(_riverSystem);
        worldBuilder.AddSystem(_nodeAnimationUpdateSystem);
        // worldBuilder.AddSystem(_particleSystemSystem);
        // worldBuilder.AddSystem(_particleSystem);
    }

        public void Update(GameTime gameTime) {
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

            if (deltaTime > 0) {
                PhysicsSimulation.Singleton.PhysicsSim.Timestep(deltaTime);
            }

            _dynamicBodyTransformUpdateSystem.Update(gameTime);
            _transformUpdateSystem.Update(gameTime);

            // _colorUpdateSystem.Update(gameTime);
            _itemSystem.Update(gameTime);
            _forgeSystem.Update(gameTime);
            _mapSystem.Update(gameTime);
            _altarSystem.Update(gameTime);
            _areaSystem.Update(gameTime);
            _bombSystem.Update(gameTime);
            _riverSystem.Update(gameTime);
            _nodeAnimationUpdateSystem.Update(gameTime);
            // _particleSystemSystem.Update(gameTime);
            // _particleSystem.Update(gameTime);
    }
}