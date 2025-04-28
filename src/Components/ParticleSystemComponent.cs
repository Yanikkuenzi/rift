using System.Numerics;
using BepuPhysics;

namespace Rift.Components
{
 
    public class ParticleSystemComponent
    {
        public Vector3 Direction; // Launch direction of the particles
        public float DirectionSpread; // Spread of the angle of the launched particles
        public float Speed; // Exit speed of the particles
        public float SpeedSpread; // Exit speed of the particles
        public float ParticleLifetime; // Lifetime of the particles in seconds
        public float ParticleLifetimeSpread; // Lifetime of the particles in seconds
        public float SpawnRate; // Expected number of particles per second
        public float Scale; // Size of the particles
        public float ScaleSpread; // Spread of the scale of the particles
        public string Material; // Expected number of particles per second
        public bool AffectedByGravity; // Expected number of particles per second

        public ParticleSystemComponent(Vector3 direction, float speed, float particleLifetime, float scale,
                                        float spawnRate, float speedSpread = 0f, float directionSpread = 0f,
                                        float particleLifetimeSpread = 0f, float scaleSpread = 0f, string material = "DarkGray",
                                        bool affectedByGravity = true) {
            Direction = direction;
            DirectionSpread = directionSpread;
            Speed = speed;
            SpeedSpread = speedSpread;
            ParticleLifetime = particleLifetime;
            ParticleLifetimeSpread = particleLifetimeSpread;
            SpawnRate = spawnRate;
            Scale = scale;
            ScaleSpread = scaleSpread;
            Material = material;
            AffectedByGravity = affectedByGravity;
        }
    }
}