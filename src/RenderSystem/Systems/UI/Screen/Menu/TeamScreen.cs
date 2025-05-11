using Microsoft.Xna.Framework;
using Rift.Components.FiniteStateMachines;
using Rift.Components;
using Rift.Enums;
using DefaultEcs;
//Leroy
using System;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System.Linq;
using Rift.UpdateSystem.Systems;
using Rift.Loaders;
using ImGuiNET;
using Rift.RenderSystem.Utils;
using Vector2 = System.Numerics.Vector2;
using System.Drawing.Text;



public class TeamScreen : IScreenBase{
        private Dictionary<PlayerIndex, GamePadState> previousGamepadStates = new();
    private KeyboardState previousKeyboardState;

    public TeamScreen() {
      
    }


    public override void Draw(GameTime gameTime)
    {
        DrawBackground();
        DrawTeamBlocks();
        DrawPlayerController();
        if (PlayerServices.Singleton.CanStartGame()){
            DrawStartGameButton();
        }
        
    
    }

    private void DrawBackground()
    {
        var backgroundTex = AssetLoader.Singleton.GetImGuiPointer("TeamScreen");
    
        float screenWidth = DX11Params.Singleton.Width;
        float screenHeight = DX11Params.Singleton.Height;
    
        ImGui.GetBackgroundDrawList().AddImage(
        backgroundTex,
        new Vector2(0, 0), 
        new Vector2(screenWidth, screenHeight)
        );
    }

    public override void Update(GameTime gameTime)
    {   

        if (GameState.GetGameStateFSM().CurrentState == EGameState.TeamChoice ||
            GameState.GetGameStateFSM().CurrentState == EGameState.TeamChoiceTut)
        {
            IsActive = true;

            foreach (Players player in Enum.GetValues(typeof(Players)))
        {
            var playerIndex = (PlayerIndex)player;
            changeTeam(player);
            CharacterComponent character = PlayerServices.Singleton.GetCharacterComponent(player);
            if(playerIndex == PlayerIndex.One)
            {
               Logger.Leroy("UI").Information("Player 1 Team: {0}", character.Team);
            }
            
            
        }
        
        UpdateInputStates();

            
        }

        else{
            IsActive = false;
        }


        
    }

    private void UpdateInputStates()
{
    previousKeyboardState = Keyboard.GetState();

    foreach (PlayerIndex playerIndex in Enum.GetValues(typeof(PlayerIndex)))
    {
        previousGamepadStates[playerIndex] = GamePad.GetState(playerIndex);
    }
}


    private void changeTeam(Players player)
    {
        PlayerIndex playerIndex = (PlayerIndex)player;
        CharacterComponent character = PlayerServices.Singleton.GetCharacterComponent(player);
        Teams team = character.Team;

        if(CheckInputPressed(Keys.A, Buttons.LeftThumbstickLeft, playerIndex) || CheckInputPressed(Keys.Left, Buttons.DPadLeft, playerIndex))
        {

            switch (team)
            {
                case Teams.Unassigned:
                    character.Team = Teams.WaterTeam;
                    break;
                case Teams.FireTeam:
                    character.Team = Teams.Unassigned;
                    break;
                case Teams.WaterTeam:
                    break;
            }
        }
        else if(CheckInputPressed(Keys.D, Buttons.LeftThumbstickRight, playerIndex) || CheckInputPressed(Keys.Right, Buttons.DPadRight, playerIndex))
        {

    
           switch (team)
           {
               case Teams.Unassigned:
                   character.Team = Teams.FireTeam;
                   break;
               case Teams.FireTeam:
                   break;
               case Teams.WaterTeam:
                    character.Team = Teams.Unassigned;
                   break;
           }
        }   
    }

    private bool CheckInputPressed(Keys keyboardKey, Buttons gamepadButton, PlayerIndex player)
    {
    var currentKeyboardState = Keyboard.GetState();
    var currentGamepadState = GamePad.GetState(player);

    bool keyPressed = currentKeyboardState.IsKeyDown(keyboardKey) && !previousKeyboardState.IsKeyDown(keyboardKey);
    bool buttonPressed = false;

    if (currentGamepadState.IsConnected && previousGamepadStates.TryGetValue(player, out var prevState))
    {
        buttonPressed = currentGamepadState.IsButtonDown(gamepadButton) &&
                        !prevState.IsButtonDown(gamepadButton);
    }

    return keyPressed || buttonPressed;
    }   

    private void DrawTeamBlocks()
    {
        var fireTex = AssetLoader.Singleton.GetImGuiPointer("TeamFire");
        var waterTex = AssetLoader.Singleton.GetImGuiPointer("TeamWater");

        ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoTitleBar |
                                        ImGuiWindowFlags.NoResize |
                                        ImGuiWindowFlags.NoMove |
                                        ImGuiWindowFlags.NoBackground |
                                        ImGuiWindowFlags.NoInputs |
                                        ImGuiWindowFlags.NoScrollbar;

        // Define reference resolution
        float referenceWidth = 1920f;
        float referenceHeight = 1080f;

        // Get actual screen resolution
        float screenWidth = DX11Params.Singleton.Width;
        float screenHeight = DX11Params.Singleton.Height;

        // Use uniform scaling to preserve aspect ratio
        float uniformScale = Math.Min(screenWidth / referenceWidth, screenHeight / referenceHeight);

        // Define image size in reference units (768x1152)
        float referenceImageWidth = 768f;
        float referenceImageHeight = 1152f;

        float imageSizeWidth = referenceImageWidth * uniformScale;
        float imageSizeHeight = referenceImageHeight * uniformScale;

        // Offset from center for separation
        float referenceOffset = 200f;
        float offset = referenceOffset * uniformScale;

        // Calculate positions for left and right blocks
        Vector2 leftCenter = new Vector2(
            (screenWidth / 2f) - (imageSizeWidth * 1.5f) + offset,
            (screenHeight / 2f) - (imageSizeHeight / 2f)
        );

        Vector2 rightCenter = new Vector2(
            (screenWidth / 2f) + (imageSizeWidth * 0.5f) - offset,
            (screenHeight / 2f) - (imageSizeHeight / 2f)
        );

        // Draw left (Water team)
        ImGui.SetNextWindowPos(leftCenter, ImGuiCond.Always);
        ImGui.SetNextWindowSize(new Vector2(imageSizeWidth, imageSizeHeight), ImGuiCond.Always);
        ImGui.Begin("LeftImage", windowFlags);
        ImGui.Image(waterTex, new Vector2(imageSizeWidth, imageSizeHeight));
        ImGui.End();

        // Draw right (Fire team)
        ImGui.SetNextWindowPos(rightCenter, ImGuiCond.Always);
        ImGui.SetNextWindowSize(new Vector2(imageSizeWidth, imageSizeHeight), ImGuiCond.Always);
        ImGui.Begin("RightImage", windowFlags);
        ImGui.Image(fireTex, new Vector2(imageSizeWidth, imageSizeHeight));
        ImGui.End();
    }


    private void DrawPlayerController()
{
    var controllerTex = AssetLoader.Singleton.GetImGuiPointer("Controller");

    ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoTitleBar |
                                    ImGuiWindowFlags.NoResize |
                                    ImGuiWindowFlags.NoMove |
                                    ImGuiWindowFlags.NoBackground |
                                    ImGuiWindowFlags.NoScrollbar |
                                    ImGuiWindowFlags.NoInputs;

    // Reference resolution (used for relative scaling)
    float referenceWidth = 1920f;
    float referenceHeight = 1080f;

    // Actual screen resolution
    float screenWidth = DX11Params.Singleton.Width;
    float screenHeight = DX11Params.Singleton.Height;

    // Use uniform scaling to avoid aspect ratio distortion
    float uniformScale = Math.Min(screenWidth / referenceWidth, screenHeight / referenceHeight);

    // Controller image size
    float imageSizeWidth = 150f * uniformScale;
    float imageSizeHeight = 150f * uniformScale;

    // Vertical spacing between players
    float verticalSpacing = 150f * uniformScale;

    // Starting Y position (20% down the screen in reference terms, adjusted by uniform scale)
    Vector2 startPos = new Vector2(
        screenWidth / 2f - imageSizeWidth / 2f,
        referenceHeight * 0.2f * uniformScale
    );

    // Horizontal offset per team
    float teamShift = 560f * uniformScale;

    // Draw each player's controller
    foreach (Players player in Enum.GetValues(typeof(Players)))
    {
        // Get character info
        CharacterComponent character = PlayerServices.Singleton.GetCharacterComponent(player);
        Teams team = character.Team;

        // Determine horizontal offset based on team
        float horizontalOffset = team switch
        {
            Teams.WaterTeam => -teamShift,
            Teams.FireTeam => teamShift,
            _ => 0f
        };

        // Vertical offset based on player index
        float verticalOffset = verticalSpacing * (int)player;

        // Final position
        Vector2 playerControllerPos = new Vector2(
            startPos.X + horizontalOffset,
            startPos.Y + verticalOffset
        );

        // Draw the controller image
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(0, 0));
        ImGui.SetNextWindowPos(playerControllerPos, ImGuiCond.Always);
        ImGui.SetNextWindowSize(new Vector2(imageSizeWidth, imageSizeHeight), ImGuiCond.Always);
        ImGui.Begin($"PlayerController{player}", windowFlags);
        ImGui.Image(controllerTex, new Vector2(imageSizeWidth, imageSizeHeight));
        ImGui.End();
        ImGui.PopStyleVar();
    }
}


    private void DrawStartGameButton()
{
    var startTex = AssetLoader.Singleton.GetImGuiPointer("Start");

    ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoTitleBar |
                                    ImGuiWindowFlags.NoResize |
                                    ImGuiWindowFlags.NoMove |
                                    ImGuiWindowFlags.NoBackground |
                                    ImGuiWindowFlags.NoScrollbar |
                                    ImGuiWindowFlags.NoInputs;

    // Define reference resolution
    float referenceWidth = 1920f;
    float referenceHeight = 1080f;

    // Get current screen resolution
    float screenWidth = DX11Params.Singleton.Width;
    float screenHeight = DX11Params.Singleton.Height;

    // Uniform scaling to maintain consistency across aspect ratios
    float uniformScale = Math.Min(screenWidth / referenceWidth, screenHeight / referenceHeight);

    // Button size at reference scale
    float referenceImageWidth = 274f;
    float referenceImageHeight = 117f;

    // Scaled size
    float imageSizeWidth = referenceImageWidth * uniformScale;
    float imageSizeHeight = referenceImageHeight * uniformScale;

    // Optional margin from bottom
    float bottomMargin = 50f * uniformScale;

    // Center-bottom position
    float posX = (screenWidth - imageSizeWidth) / 2f;
    float posY = screenHeight - imageSizeHeight - bottomMargin;

    Vector2 position = new Vector2(posX, posY);

    ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(0, 0));
    ImGui.SetNextWindowPos(position, ImGuiCond.Always);
    ImGui.SetNextWindowSize(new Vector2(imageSizeWidth, imageSizeHeight), ImGuiCond.Always);
    ImGui.Begin("StartGameButton", windowFlags);
    ImGui.Image(startTex, new Vector2(imageSizeWidth, imageSizeHeight));
    ImGui.End();
    ImGui.PopStyleVar();
}











}