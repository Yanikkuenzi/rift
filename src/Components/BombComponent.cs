// Maddie
using System.Numerics;
using Microsoft.Xna.Framework;
using Rift.Config;

namespace Rift.Components
{
    public class BombComponent
    {
        public Enums.BombTypes BombType { get; private set; }

        public Enums.BombEffects Effect { get; private set; } // we want to assign multiple possible effects to one bomb

        public PhysicsSimulation _physicsSimulation;
        
        public float ExplosionRadius { get; private set; }
        public float EffectDuration { get; private set; }
        
        public float CountdownDuration { get; private set; }
        public float ExplosionDuration { get; private set; } = GameConfig.Bomb.ExplosionDuration;
        
        public BombComponent(Enums.BombTypes bombType, PhysicsSimulation physicsSimulation)
        {
            BombType = bombType;
            _physicsSimulation = physicsSimulation;
            SetAttributes(bombType);
        }

        public BombComponent(Enums.BombTypes bombType)
        {
            BombType = bombType;
            SetAttributes(bombType);
        }

        private void SetAttributes(Enums.BombTypes bombType) {
            
            switch (bombType)
            {
                case Enums.BombTypes.StandardBomb:
                    ExplosionRadius = GameConfig.Bomb.StandardBombRadius;
                    CountdownDuration = GameConfig.Bomb.StandardBombCountdown;
                    EffectDuration = GameConfig.Bomb.StandardBombEffectDuration;
                    break;
                    
                case Enums.BombTypes.RiverBomb:
                    ExplosionRadius = GameConfig.Bomb.RiverBombRadius;
                    CountdownDuration = GameConfig.Bomb.RiverBombCountdown;
                    EffectDuration = GameConfig.Bomb.RiverBombEffectDuration;
                    break;
                    
                    
                default:
                    ExplosionRadius = GameConfig.Bomb.StandardBombRadius;
                    CountdownDuration = GameConfig.Bomb.StandardBombCountdown;
                    EffectDuration = GameConfig.Bomb.StandardBombEffectDuration;
                    break;
            }
        }
        
    }
}