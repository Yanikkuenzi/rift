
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

        private PhysicsSimulation _physicsSimulation;
        public MovementSystemManager(WorldBuilder worldBuilder, PhysicsSimulation physicsSimulation)
        {
                _physicsSimulation = physicsSimulation;
                _movementUpdateSystem = new MovementUpdateSystem();
                _transformUpdateSystem = new TransformUpdateSystem();
                _dynamicBodyPhysicsUpdateSystem = new DynamicBodyPhysicsUpdateSystem(_physicsSimulation);
                _dynamicBodyTransformUpdateSystem = new DynamicBodyTransformUpdateSystem(physicsSimulation);
                _colorUpdateSystem = new ColorUpdateSystem(physicsSimulation);
                _playerFSMUpdateSystem = new PlayerFSMUpdateSystem(physicsSimulation);
                _forgeSystem = new ForgeSystem();
                _kinematicBodyPhysicsUpdateSystem = new KinematicBodyPhysicsUpdateSystem(physicsSimulation);
                worldBuilder.AddSystem(_movementUpdateSystem);
                worldBuilder.AddSystem(_transformUpdateSystem);
                worldBuilder.AddSystem(_dynamicBodyPhysicsUpdateSystem);
                worldBuilder.AddSystem(_dynamicBodyTransformUpdateSystem);
                worldBuilder.AddSystem(_colorUpdateSystem);
                worldBuilder.AddSystem(_playerFSMUpdateSystem);
                worldBuilder.AddSystem(_forgeSystem);
                worldBuilder.AddSystem(_kinematicBodyPhysicsUpdateSystem);
        }

        public void Update(GameTime gameTime)
        {

                float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

                // takes user input and gives base velocity
                _playerFSMUpdateSystem.Update(gameTime);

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
                _forgeSystem.Update(gameTime);
                _colorUpdateSystem.Update(gameTime);

        }
}