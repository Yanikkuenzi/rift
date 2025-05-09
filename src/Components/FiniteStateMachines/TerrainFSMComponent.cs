using System;
using Microsoft.Xna.Framework;
using Stateless;
using Rift.Config;
using System.Drawing.Text;
using DefaultEcs;
using Rift.AudioSystem;

namespace Rift.Components.FiniteStateMachines
{
    public enum TerrainState { Falling, Walkable, Blocked, Destroyed };
    public enum TerrainTrigger { Block, Unblock, Destroy };

    public class TerrainStateMachineComponent : StateMachineComponent<TerrainState, TerrainTrigger>
    {

        public bool convertToStatic = false;
        
        private bool playedSFX = false;

        private float Epsilon = 0.0001f;

        public TerrainStateMachineComponent(TerrainState startState) : base(startState)
        {
            _stateMachine.Configure(TerrainState.Falling)
                .Permit(TerrainTrigger.Block, TerrainState.Blocked);

            _stateMachine.Configure(TerrainState.Walkable)
                .Permit(TerrainTrigger.Block, TerrainState.Blocked)
                .Permit(TerrainTrigger.Destroy, TerrainState.Destroyed).OnEntry(() => playedSFX = false);

            _stateMachine.Configure(TerrainState.Blocked)
                .Permit(TerrainTrigger.Unblock, TerrainState.Walkable)
                .Permit(TerrainTrigger.Destroy, TerrainState.Destroyed)
                .OnEntry(() =>
                {
                    Logger.Yanik("Bomb").Information("Bomb is inactive (in deposit station)");
                    convertToStatic = true;
                    playedSFX = false;
                });
        }

        public void UpdateState(GameTime gameTime, Entity entity)
        {


            if (CurrentState == TerrainState.Falling)
            {
                if (!playedSFX) 
                {
                    FMODSoundEffectsSystem.Instance.PlaySound(GameConfig.Audio.RocksFall, 0.2f);
                    playedSFX = true;
                }


                PhysicsSimulation physicsSimulation = PhysicsSimulation.Singleton;
                var terrainComponent = entity.Get<TerrainComponent>();
                var transformComponent = entity.Get<TransformComponent>();
                DynamicPhysicsComponent physics = entity.Get<DynamicPhysicsComponent>();

                var bodyHandle = physics.Body.Handle;
                var bodyReference = physicsSimulation.PhysicsSim.Bodies.GetBodyReference(bodyHandle);

                Logger.Aimen("Terrain").Information("Speed of terrain: " + bodyReference.Velocity.Linear.Y);

                if (Math.Abs(bodyReference.Velocity.Linear.Y) < Epsilon && transformComponent.Position.Y < 10f) // happens when terrain is on the ground
                {
                    transformComponent.Position = new System.Numerics.Vector3(transformComponent.Position.X, terrainComponent.Position.Y - 0.5f, transformComponent.Position.Z);
                    _stateMachine.Fire(TerrainTrigger.Block);
                }
            }

        }
    }
}

