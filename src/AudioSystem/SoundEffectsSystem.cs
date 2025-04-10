using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using Rift.Components.Audio;
using Rift.Config;
using Matrix = System.Numerics.Matrix4x4;
using Vector3 = System.Numerics.Vector3;
namespace Rift.AudioSystem
{
    public class SoundEffectsSystem
    {
        private static SoundEffectsSystem _instance;
        public static SoundEffectsSystem Instance => _instance;
        
        private World _world;
        private Entity _soundEffectsEntity;
        private SoundEffectsComponent _soundEffectsComponent;
        
        public static void Initialize(World world)
        {
            if (_instance == null)
            {
                _instance = new SoundEffectsSystem(world);
            }
        }
        
        private SoundEffectsSystem(World world)
        {
            _world = world;
            
            _soundEffectsEntity = _world.CreateEntity();
            _soundEffectsComponent = new SoundEffectsComponent();
            _soundEffectsEntity.Attach(_soundEffectsComponent);
            
            Logger.Maddie("Audio").Information("SoundEffectsSystem initialized");
        }
        
        public void PlayRandomSound(string groupName, float volume = 1.0f)
        {
            _soundEffectsComponent.PlayRandomSound(groupName, volume);
        }
        
        public void PlaySound(string soundKey, float volume = 1.0f)
        {
            _soundEffectsComponent.PlaySound(soundKey, volume);
        }

        public void PlayRandomSpatialSound(string soundKey, Vector3 position, float volume = 1.0f)
        {
            _soundEffectsComponent.PlayRandomSpatialSound(soundKey, position, volume);
        }

        public void PlaySpatialSound(string soundKey, Vector3 position, float volume = 1.0f)
        {
            _soundEffectsComponent.PlaySpatialSound(soundKey, position, volume);
        }
    }
}