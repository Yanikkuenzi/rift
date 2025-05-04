
using BepuPhysics;
using DefaultEcs;
using DefaultEcs.System;
using Microsoft.Xna.Framework;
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
    private ForgeSystem _forgeSystem;
    private ItemSystem _itemSystem;
    private AltarSystem _altarSystem;
    private EffectSystem _effectSystem;
    private AreaSystem _areaSystem;

    private TerrainSystem _terrainSystem;

    private NodeAnimationUpdateSystem _nodeAnimationUpdateSystem;
    private BombSystem _bombSystem;
    private ParticleSystem _particleSystem;
    private ParticleSystemSystem _particleSystemSystem;
    private RiverSystem _riverSystem;

    private TutorialServices _tutorialServices;


    public ISystem<GameTime> MovementUpdateSystem;

    public MovementSystemManager(World world)
    {
        _movementUpdateSystem = new MovementUpdateSystem(world);
        _transformUpdateSystem = new TransformUpdateSystem(world);
        _dynamicBodyPhysicsUpdateSystem = new DynamicBodyPhysicsUpdateSystem(world);
        _dynamicBodyTransformUpdateSystem = new DynamicBodyTransformUpdateSystem(world);
        _kinematicBodyPhysicsUpdateSystem = new KinematicBodyPhysicsUpdateSystem(world);

        _playerFSMUpdateSystem = new PlayerFSMUpdateSystem(world);
        _forgeSystem = new ForgeSystem(world);
        _itemSystem = new ItemSystem(world);
        _altarSystem = new AltarSystem(world);
        _areaSystem = new AreaSystem(world);
        _terrainSystem = new TerrainSystem(world);
        _effectSystem = new EffectSystem(world);
        _bombSystem = new BombSystem(world);
        _riverSystem = new RiverSystem(world);
        _nodeAnimationUpdateSystem = new NodeAnimationUpdateSystem(world);
        _particleSystem = new ParticleSystem(world);
        _particleSystemSystem = new ParticleSystemSystem(world);
        TutorialServices.Initialize(_areaSystem, world);

        MovementUpdateSystem = new SequentialSystem<GameTime>(
            _playerFSMUpdateSystem,
            _movementUpdateSystem,
            _kinematicBodyPhysicsUpdateSystem,
            _dynamicBodyPhysicsUpdateSystem,
            new ActionSystem<GameTime>(stepPhysics),
            _dynamicBodyTransformUpdateSystem,
            _transformUpdateSystem,
            _itemSystem,
            _forgeSystem,
            _altarSystem,
            _effectSystem,
            _areaSystem,
            _terrainSystem,
            _bombSystem,
            _riverSystem,
            _nodeAnimationUpdateSystem,
            _particleSystem,
            _particleSystemSystem
        );

    }

    private void stepPhysics(GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (deltaTime > 0)
        {
            PhysicsSimulation.Singleton.PhysicsSim.Timestep(deltaTime);
        }

    }
}