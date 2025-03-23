// Maddie
using System.Numerics;
using Microsoft.Xna.Framework;
using Rift.Config;

namespace Rift.Components
{
    public class BombComponent
    {
        public Enums.BombTypes BombType { get; private set; }
        public Enums.Players Owner { get; private set; }
        
        public float ExplosionRadius { get; private set; }
        public float EffectDuration { get; private set; }
        public Enums.BombEffects Effect { get; private set; } // we want to assign multiple possible effects to one bomb
        
        public float CountdownDuration { get; private set; }
        public float ExplosionDuration { get; private set; }
        
        public float Weight { get; private set; }
        public float MaxThrowForce { get; private set; }
        
        public BombComponent(Enums.BombTypes bombType)
        {
            BombType = bombType;
            
            switch (bombType)
            {
                case Enums.BombTypes.StandardBomb:
                    Weight = 1.0f; // also should put these values in game config 
                    MaxThrowForce = 15.0f;
                    ExplosionRadius = GameConfig.Bomb.StandardBombRadius;
                    break;
                    
                case Enums.BombTypes.RiverBomb:
                    Weight = 1.5f;
                    MaxThrowForce = 12.0f; // not sure yet if these are legit properties for the river bomb
                    ExplosionRadius = GameConfig.Bomb.RiverBombRadius;
                    break;
                    
                default:
                    Weight = 1.0f;
                    MaxThrowForce = 15.0f;
                    ExplosionRadius = GameConfig.Bomb.StandardBombRadius;
                    break;
            }
        }
        
        // We're gonna want to have a charger and throw force -- TODO : Rreplace with bepu physics
        public float CalculateThrowForce(float chargeTime, float maxChargeTime)
        {
            float normalizedCharge = System.Math.Clamp(chargeTime / maxChargeTime, 0.2f, 1.0f);
            
            float forceCurve = normalizedCharge * normalizedCharge; 
            
            return forceCurve * MaxThrowForce;
        }
        
    }
}