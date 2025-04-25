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
        public float Lifetime; // Lifetime of the particles in seconds
        public float LifetimeSpread; // Lifetime of the particles in seconds
        public float SpawnRate; // Expected number of particles per second
        public float Scale; // Expected number of particles per second
        public float ScaleSpread; // Expected number of particles per second

        public ParticleSystemComponent(Vector3 direction, float speed, float lifetime, float scale,
                                        float spawnRate, float speedSpread = 0f, float directionSpread = 0f,
                                        float lifetimeSpread = 0f, float scaleSpread = 0f) {
            Direction = direction;
            DirectionSpread = directionSpread;
            Speed = speed;
            SpeedSpread = speedSpread;
            Lifetime = lifetime;
            LifetimeSpread = lifetimeSpread;
            SpawnRate = spawnRate;
            Scale = scale;
            ScaleSpread = scaleSpread;
        }

    }
}