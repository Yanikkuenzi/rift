using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using Rift.Components.Audio;
using Rift.Components.FiniteStateMachines;

namespace Rift.AudioSystem
{
    public class MusicSystem
    {
        private static MusicSystem _instance;
        public static MusicSystem Instance => _instance;
       
        private World _world;
        private Entity _musicEntity;
        private MusicComponent _musicComponent;
        private MusicStateMachineComponent _musicStateMachine;
        private GameStateMachineComponent _gameFSM;
       
        public static void Initialize(World world)
        {
            if (_instance == null)
            {
                _instance = new MusicSystem(world);
            }
        }
       
        public MusicSystem(World world)
        {
            _world = world;
           
            _musicEntity = _world.CreateEntity();
           
            _musicStateMachine = new MusicStateMachineComponent();
            _musicComponent = new MusicComponent(_musicStateMachine);
           
            _musicEntity.Attach(_musicStateMachine);
            _musicEntity.Attach(_musicComponent);
        }
       
        public void Update(GameTime gameTime)
        {
            _musicStateMachine.UpdateState(gameTime);
        }
       
        public MusicState GetCurrentMusicState()
        {
            return _musicComponent?.GetCurrentState() ?? MusicState.MainMenu;
        }
    }
}
