
using Microsoft.Xna.Framework;
using ImDrawIdx = System.UInt16;
using Rift.Backend;
using MonoGame.Extended.ECS;
using DefaultEcs;


namespace Rift.RenderSystem.Systems.UI
{
    class UIRenderSystem
    {
       
        public ImGuiInputManager manager;

        private StartMenu _startMenu;
        private LoadingScreen _loadingScreen;

        private GameHUD _gameHUD;

        private PauseScreen _pauseScreen;

        private VictoryScreen _victoryScreen;

        private RestartScreen _restartScreen;

        private SettingsScreen _settingsScreen;

        private TutorialScreen _tutorialScreen;

        private CharacterScreen _characterScreen;

        private TeamScreen _teamScreen;

        private StatsScreen _statsScreen;

        private StoryScreen _storyScreen;


        public UIRenderSystem()
        {

            _startMenu = new StartMenu();
            _loadingScreen = new LoadingScreen();
            _gameHUD = new GameHUD();
            _pauseScreen = new PauseScreen();
            _victoryScreen = new VictoryScreen();
            _restartScreen = new RestartScreen();
            _settingsScreen = new SettingsScreen();
            _tutorialScreen = new TutorialScreen();
            _teamScreen = new TeamScreen();
            _characterScreen = new CharacterScreen();
            _statsScreen = new StatsScreen();
            _storyScreen = new StoryScreen();

            
        }

        public void Update(GameTime gameTime)
        {
            ImGuiManager.Singleton.BeforeUpdate(gameTime);

            _startMenu.Update(gameTime);
            _loadingScreen.Update(gameTime);
            _gameHUD.Update(gameTime);
            _pauseScreen.Update(gameTime);
            _victoryScreen.Update(gameTime);
            _restartScreen.Update(gameTime);  
            _settingsScreen.Update(gameTime);
            _tutorialScreen.Update(gameTime);
            _characterScreen.Update(gameTime);
            _teamScreen.Update(gameTime);
            _statsScreen.Update(gameTime);
            _storyScreen.Update(gameTime);
            

            ImGuiManager.Singleton.AfterUpdate(gameTime);
        }

        public void Draw(GameTime gameTime)
        {
            ImGuiManager.Singleton.BeforeDraw(gameTime);
        
            if(_startMenu.IsActive){
                _startMenu.Draw(gameTime);
            }

            if (_loadingScreen.IsActive){
                _loadingScreen.Draw(gameTime);
            }

            if (_gameHUD.IsActive){
                _gameHUD.Draw(gameTime);
            }

            if (_pauseScreen.IsActive){
                _pauseScreen.Draw(gameTime);
            }

            if (_victoryScreen.IsActive){
                _victoryScreen.Draw(gameTime);
            }

            if (_restartScreen.IsActive){
                _restartScreen.Draw(gameTime);
            }

            if(_settingsScreen.IsActive){
                _settingsScreen.Draw(gameTime);
            }

            if(_tutorialScreen.IsActive){
                _tutorialScreen.Draw(gameTime);
            }

            if(_characterScreen.IsActive){
                _characterScreen.Draw(gameTime);
            }

            if(_teamScreen.IsActive){
                _teamScreen.Draw(gameTime);
            }

            if(_statsScreen.IsActive){
                _statsScreen.Draw(gameTime);
            }

            if(_storyScreen.IsActive){
                _storyScreen.Draw(gameTime);
            }

            //DebugScreen.Singleton.Draw(gameTime);
            // DebugScreen.Singleton.Draw(gameTime);

            ImGuiManager.Singleton.AfterDraw(gameTime);
        }

    }
}
