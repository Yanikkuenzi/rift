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



public class TeamScreen : IScreenBase{
        private Dictionary<PlayerIndex, GamePadState> previousGamepadStates = new();
    private KeyboardState previousKeyboardState;

    public TeamScreen() {
      
    }


    public override void Draw(GameTime gameTime)
    {
        DrawTeamBlocks();
        DrawPlayerController();
        
    
    }

    public override void Update(GameTime gameTime)
    {   

        if (GameState.GetGameStateFSM().CurrentState == EGameState.TeamChoice)
        {
            IsActive = true;

            
        }

        else{
            IsActive = false;
        }


        foreach (Players player in Enum.GetValues(typeof(Players)))
        {
            var playerIndex = (PlayerIndex)player;
            changeTeam(player);
            CharacterComponent character = PlayerServices.Singleton.GetCharacterComponent(player);
            
            
            
        }
        
        UpdateInputStates();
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

    ImGuiWindowFlags windowFlags = ImGuiWindowFlags.NoTitleBar |
                                    ImGuiWindowFlags.NoResize |
                                    ImGuiWindowFlags.NoMove |
                                    ImGuiWindowFlags.NoBackground |
                                    ImGuiWindowFlags.NoScrollbar;

    // Define reference resolution (e.g., 1920x1080)
    float referenceWidth = 1920f;
    float referenceHeight = 1080f;

    // Get the current screen resolution
    float screenWidth = DX11Params.Singleton.Width;  // Actual screen width
    float screenHeight = DX11Params.Singleton.Height; // Actual screen height

    // Calculate scaling factors based on the current screen resolution
    float scaleX = screenWidth / referenceWidth;
    float scaleY = screenHeight / referenceHeight;

    // Define the size of the images in reference resolution (e.g., 512x512 at 1920x1080)
    float referenceImageSize = 512f;  // 512x512 image in reference resolution

    // Calculate scaled image size
    float imageSizeWidth = referenceImageSize * scaleX;  // Scaled width
    float imageSizeHeight = referenceImageSize * scaleY; // Scaled height

    // Define offset (e.g., 150px offset at 1920x1080) and scale it
    float referenceOffset = 150f;  // Reference offset at 1920x1080
    float offset = referenceOffset * scaleX;  // Scaled offset based on screen width

    // Calculate positions for the left and right images, closer to the center
    Vector2 leftCenter = new Vector2((screenWidth / 2f) - (imageSizeWidth * 1.5f) + offset, (screenHeight / 2f) - (imageSizeHeight / 2f));
    Vector2 rightCenter = new Vector2((screenWidth / 2f) + (imageSizeWidth * 0.5f) - offset, (screenHeight / 2f) - (imageSizeHeight / 2f));

    // Draw left image
    ImGui.SetNextWindowPos(leftCenter, ImGuiCond.Always);
    ImGui.SetNextWindowSize(new Vector2(imageSizeWidth, imageSizeHeight), ImGuiCond.Always);
    ImGui.Begin("LeftImage", windowFlags);
    ImGui.Image(fireTex, new Vector2(imageSizeWidth, imageSizeHeight));
    ImGui.End();

    // Draw right image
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
                                    ImGuiWindowFlags.NoScrollWithMouse |
                                    ImGuiWindowFlags.NoCollapse |
                                    ImGuiWindowFlags.NoScrollbar;

    // Define reference resolution (e.g., 1920x1080)
    float referenceWidth = 1920f;
    float referenceHeight = 1080f;

    // Get the current screen resolution
    float screenWidth = DX11Params.Singleton.Width;
    float screenHeight = DX11Params.Singleton.Height;

    // Calculate scaling factors based on the current screen resolution
    float scaleX = screenWidth / referenceWidth;
    float scaleY = screenHeight / referenceHeight;

    // Set the image size to 64x64
    float imageSizeWidth = 64f * scaleX;
    float imageSizeHeight = 64f * scaleY;

    // Define vertical spacing between controllers
    float verticalSpacing = 80f * scaleY;

    // Define starting position for player controllers
    Vector2 startPos = new Vector2(screenWidth / 2f - imageSizeWidth / 2f, screenHeight * 0.4f * scaleY);

    // Define horizontal shift amount based on the team
    float teamShift = 250f * scaleX;

    // Loop through all players to draw their controllers
    foreach (Players player in Enum.GetValues(typeof(Players)))
    {
        // Get the player's character component and team
        CharacterComponent character = PlayerServices.Singleton.GetCharacterComponent(player);
        Teams team = character.Team;

        // Calculate horizontal position adjustment based on team
        float horizontalOffset = 0f;
        switch (team)
        {
            case Teams.WaterTeam:
                horizontalOffset = -teamShift; // Move to the left for Water team
                break;
            case Teams.FireTeam:
                horizontalOffset = teamShift; // Move to the right for Fire team
                break;
            case Teams.Unassigned:
                horizontalOffset = 0f; // No offset for Unassigned
                break;
        }

        // Calculate player-specific vertical offset based on the player enum value
        // This ensures each player has a consistent vertical placement regardless of team
        float verticalOffset = verticalSpacing * (int)player;

        // Define the position for each player
        Vector2 playerControllerPos = new Vector2(
            startPos.X + horizontalOffset, 
            startPos.Y + verticalOffset
        );

        // For debugging: print the player's current team and position
        Logger.Leroy("TeamScreen").Information($"Drawing Player {player}, Team: {team}, Position: {playerControllerPos}");

        // Draw the controller
        ImGui.SetNextWindowPos(playerControllerPos, ImGuiCond.Always);
        ImGui.SetNextWindowSize(new Vector2(imageSizeWidth, imageSizeHeight), ImGuiCond.Always);
        ImGui.Begin($"PlayerController{player}", windowFlags);
        ImGui.Image(controllerTex, new Vector2(imageSizeWidth, imageSizeHeight));
        ImGui.End();
    }
}










}