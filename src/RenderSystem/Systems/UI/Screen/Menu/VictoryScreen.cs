using ImGuiNET;
using Microsoft.Xna.Framework;
using Rift.Config;
using Rift.Components.FiniteStateMachines;
using Rift.RenderSystem.Utils;
using Rift.Loaders;
using System;
using Vector2 = System.Numerics.Vector2;
using Vector4 = System.Numerics.Vector4;

public class VictoryScreen : IScreenBase
{
    private EGameState _winner;
    private EGameState _loser;
    
    private float _animationTime = 0f;
    private bool _isAnimating = false;
    private const float ANIMATION_DURATION = 4.0f; 
    private nint _fireVictoryImage;
    private nint _waterVictoryImage;
    private nint _fireEffectImage;  
    private nint _waterEffectImage; 
    
    public VictoryScreen() 
    {
        _fireVictoryImage = AssetLoader.Singleton.GetImGuiPointer("VictoryScreenFire");
        _waterVictoryImage = AssetLoader.Singleton.GetImGuiPointer("VictoryScreenWater");
        
        _fireEffectImage = AssetLoader.Singleton.GetImGuiPointer("Fire_Symbol");
        _waterEffectImage = AssetLoader.Singleton.GetImGuiPointer("Water_Symbol");
    }
    
    public override void Draw(GameTime gameTime)
    {
        var windowSize = ImGui.GetIO().DisplaySize;
       
        ImGui.SetNextWindowPos(new Vector2(0, 0));
        ImGui.SetNextWindowSize(windowSize);
        
        float screenWidth = DX11Params.Singleton.Width;
        float screenHeight = DX11Params.Singleton.Height;
        
        nint effectImage = _winner == EGameState.VictoryFire ? _fireEffectImage : _waterEffectImage;
        nint victoryImage = _winner == EGameState.VictoryFire ? _fireVictoryImage : _waterVictoryImage;
        
        float centerX = screenWidth * 0.5f;
        float centerY = screenHeight * 0.5f;
        
        if (_isAnimating || IsActive) 
        {
            float progress = _animationTime / ANIMATION_DURATION;
            
            bool inSymbolPhase = progress < 0.7f && _isAnimating;
            float symbolProgress = inSymbolPhase ? progress / 0.7f : 1.0f;
            float finalImageProgress = !inSymbolPhase ? (_isAnimating ? (progress - 0.7f) / 0.3f : 1.0f) : 0.0f;
            
            if (inSymbolPhase)
            {
                float easedProgress = EaseInOutQuad(symbolProgress);
                
                float symbolStartSize = Math.Min(screenWidth, screenHeight) * 0.1f;
                float symbolEndSize = Math.Min(screenWidth, screenHeight) * 0.9f;
                float currentSymbolSize = symbolStartSize + (symbolEndSize - symbolStartSize) * easedProgress;
                
                float rotation = symbolProgress * 1.5f * 2 * (float)Math.PI; // Slowed down to 1.5 rotations
                
                float halfSize = currentSymbolSize * 0.5f;
                
                Vector2 uv0 = new Vector2(0, 0);
                Vector2 uv1 = new Vector2(1, 0);
                Vector2 uv2 = new Vector2(1, 1); 
                Vector2 uv3 = new Vector2(0, 1); 
                
                ImDrawListPtr drawList = ImGui.GetBackgroundDrawList();
                
                float sinRot = (float)Math.Sin(rotation);
                float cosRot = (float)Math.Cos(rotation);
                
                Vector2 p0 = new Vector2(
                    centerX + (-halfSize * cosRot - (-halfSize) * sinRot),
                    centerY + (-halfSize * sinRot + (-halfSize) * cosRot)
                );
                Vector2 p1 = new Vector2(
                    centerX + (halfSize * cosRot - (-halfSize) * sinRot),
                    centerY + (halfSize * sinRot + (-halfSize) * cosRot)
                );
                Vector2 p2 = new Vector2(
                    centerX + (halfSize * cosRot - halfSize * sinRot),
                    centerY + (halfSize * sinRot + halfSize * cosRot)
                );
                Vector2 p3 = new Vector2(
                    centerX + (-halfSize * cosRot - halfSize * sinRot),
                    centerY + (-halfSize * sinRot + halfSize * cosRot)
                );
                
                drawList.AddImageQuad(
                    effectImage,
                    p0, p1, p2, p3,
                    uv0, uv1, uv2, uv3,
                    ImGui.ColorConvertFloat4ToU32(new Vector4(1, 1, 1, 1))
                );
                
                int numParticles = 16;
                for (int i = 0; i < numParticles; i++)
                {
                    float particleAngle = i * (2 * (float)Math.PI / numParticles) + rotation;
                    
                    float distanceFactor = 0.8f + 0.4f * (float)Math.Sin(i * 0.7f + rotation * 2);
                    float particleDistance = halfSize * 1.2f * distanceFactor;
                    
                    float particleX = centerX + particleDistance * (float)Math.Cos(particleAngle);
                    float particleY = centerY + particleDistance * (float)Math.Sin(particleAngle);
                    
                    float sizeFactor = 0.8f + 0.4f * (float)Math.Sin(i * 1.3f + rotation);
                    float particleSize = currentSymbolSize * 0.12f * sizeFactor;
                    
                    float particleAlpha = Math.Min(1.0f, 1.5f - easedProgress * 0.7f);
                    
                    Vector2 pUv0 = new Vector2(0, 0);
                    Vector2 pUv1 = new Vector2(1, 0);
                    Vector2 pUv2 = new Vector2(1, 1);
                    Vector2 pUv3 = new Vector2(0, 1);
                    
                    float pHalfSize = particleSize/2;
                    float pSinRot = (float)Math.Sin(particleAngle);
                    float pCosRot = (float)Math.Cos(particleAngle);
                    
                    Vector2 pp0 = new Vector2(
                        particleX + (-pHalfSize * pCosRot - (-pHalfSize) * pSinRot),
                        particleY + (-pHalfSize * pSinRot + (-pHalfSize) * pCosRot)
                    );
                    Vector2 pp1 = new Vector2(
                        particleX + (pHalfSize * pCosRot - (-pHalfSize) * pSinRot),
                        particleY + (pHalfSize * pSinRot + (-pHalfSize) * pCosRot)
                    );
                    Vector2 pp2 = new Vector2(
                        particleX + (pHalfSize * pCosRot - pHalfSize * pSinRot),
                        particleY + (pHalfSize * pSinRot + pHalfSize * pCosRot)
                    );
                    Vector2 pp3 = new Vector2(
                        particleX + (-pHalfSize * pCosRot - pHalfSize * pSinRot),
                        particleY + (-pHalfSize * pSinRot + pHalfSize * pCosRot)
                    );
                    
                    drawList.AddImageQuad(
                        effectImage,
                        pp0, pp1, pp2, pp3,
                        pUv0, pUv1, pUv2, pUv3,
                        ImGui.ColorConvertFloat4ToU32(new Vector4(1, 1, 1, particleAlpha))
                    );
                }
            }
            
            if (!inSymbolPhase)
            {
                float easedProgress = _isAnimating ? EaseInOutQuad(finalImageProgress) : 1.0f;
                
                float symbolAlpha = _isAnimating ? 1.0f - easedProgress : 0.0f;
                float victoryAlpha = 1.0f;
    
                if (symbolAlpha > 0)
                {
                    float symbolSize = Math.Min(screenWidth, screenHeight) * 0.9f;
                    float halfSize = symbolSize * 0.5f;
                    
                    float finalRotation = 1.5f * 2 * (float)Math.PI; 
                    
                    Vector2 uv0 = new Vector2(0, 0);
                    Vector2 uv1 = new Vector2(1, 0);
                    Vector2 uv2 = new Vector2(1, 1);
                    Vector2 uv3 = new Vector2(0, 1);
                    
                    ImDrawListPtr drawList = ImGui.GetBackgroundDrawList();
                    
                    float sinRot = (float)Math.Sin(finalRotation);
                    float cosRot = (float)Math.Cos(finalRotation);
                    
                    Vector2 p0 = new Vector2(
                        centerX + (-halfSize * cosRot - (-halfSize) * sinRot),
                        centerY + (-halfSize * sinRot + (-halfSize) * cosRot)
                    );
                    Vector2 p1 = new Vector2(
                        centerX + (halfSize * cosRot - (-halfSize) * sinRot),
                        centerY + (halfSize * sinRot + (-halfSize) * cosRot)
                    );
                    Vector2 p2 = new Vector2(
                        centerX + (halfSize * cosRot - halfSize * sinRot),
                        centerY + (halfSize * sinRot + halfSize * cosRot)
                    );
                    Vector2 p3 = new Vector2(
                        centerX + (-halfSize * cosRot - halfSize * sinRot),
                        centerY + (-halfSize * sinRot + halfSize * cosRot)
                    );
                    
                    drawList.AddImageQuad(
                        effectImage,
                        p0, p1, p2, p3,
                        uv0, uv1, uv2, uv3,
                        ImGui.ColorConvertFloat4ToU32(new Vector4(1, 1, 1, symbolAlpha))
                    );
                }
                
                float adjustedWidth = screenWidth;
                float adjustedHeight = screenHeight;
                if (_winner == EGameState.VictoryFire)
                {
                    adjustedWidth = screenWidth + 5f;
                    adjustedHeight = screenHeight + 5f;
                }

                ImGui.GetBackgroundDrawList().AddImage(
                    victoryImage,
                    new Vector2(0, 0),
                    new Vector2(adjustedWidth, adjustedHeight),
                    new Vector2(0, 0),
                    new Vector2(1, 1),
                    ImGui.ColorConvertFloat4ToU32(new Vector4(1, 1, 1, victoryAlpha))
                );
            }
        }
       
        var windowFlags = ImGuiWindowFlags.NoTitleBar |
                          ImGuiWindowFlags.NoResize |
                          ImGuiWindowFlags.NoMove |
                          ImGuiWindowFlags.NoScrollbar |
                          ImGuiWindowFlags.NoBackground;
                         
        ImGui.Begin("Victory!", windowFlags);
       
        string winnerText = _winner == EGameState.VictoryFire ? "Fire wins" : "Water wins";
        
        if (!_isAnimating || _animationTime > ANIMATION_DURATION * 0.8f)
        {
            float progress = _isAnimating ? 
                Math.Min(1.0f, (_animationTime - ANIMATION_DURATION * 0.8f) / (ANIMATION_DURATION * 0.2f)) : 
                1.0f;
                
            float textAlpha = _isAnimating ? progress : 1.0f;
            
            float textScale = 3.0f;
            if (_isAnimating)
            {
                textScale = 2.0f + progress * 1.0f + 0.3f * (float)Math.Sin(progress * Math.PI * 6);
            }
           
            ImGui.SetWindowFontScale(textScale);
            var textSize = ImGui.CalcTextSize(winnerText);
           
            float posX = (windowSize.X - textSize.X) * 0.5f;
            float posY = (windowSize.Y - textSize.Y) * 0.67f;
           
            ImGui.SetCursorPos(new Vector2(posX, posY));
            
            if (_winner == EGameState.VictoryFire)
            {
                float g = 0.3f;
                if (_isAnimating)
                {
                    g = 0.3f + 0.4f * (float)Math.Sin(progress * Math.PI * 8);
                }
                ImGui.TextColored(new Vector4(1.0f, g, 0.0f, textAlpha), winnerText);
            }
            else
            {
                float g = 0.5f;
                if (_isAnimating)
                {
                    g = 0.5f + 0.3f * (float)Math.Sin(progress * Math.PI * 8);
                }
                ImGui.TextColored(new Vector4(0.0f, g, 1.0f, textAlpha), winnerText);
            }
        }
       
        ImGui.SetWindowFontScale(1.0f);
       
        ImGui.End();

        DrawStartGameButton();
    }

    public override void Update(GameTime gameTime)
    {  
        bool wasActive = IsActive;
        
        if (GameState.GetGameStateFSM().CurrentState == EGameState.VictoryFire)
        {
            _winner = EGameState.VictoryFire;
            _loser = EGameState.VictoryWater;
            IsActive = true;
        }
        else if (GameState.GetGameStateFSM().CurrentState == EGameState.VictoryWater)
        {
            _winner = EGameState.VictoryWater;
            _loser = EGameState.VictoryFire;
            IsActive = true;
        }
        else
        {
            IsActive = false;
        }
        
        if (IsActive && !wasActive) 
        {
            _animationTime = 0f;
            _isAnimating = true;
        }
        
        if (_isAnimating) 
        {
            _animationTime += (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            if (_animationTime >= ANIMATION_DURATION) 
            {
                _isAnimating = false;
                _animationTime = ANIMATION_DURATION; 
            }
        }
    }
    
    private float EaseInOutQuad(float x)
    {
        return x < 0.5 ? 2 * x * x : 1 - (float)Math.Pow(-2 * x + 2, 2) / 2;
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

        float referenceWidth = 1920f;
        float referenceHeight = 1080f;

        float screenWidth = DX11Params.Singleton.Width;
        float screenHeight = DX11Params.Singleton.Height;

        float uniformScale = Math.Min(screenWidth / referenceWidth, screenHeight / referenceHeight);

        float referenceImageWidth = 274f;
        float referenceImageHeight = 117f;

        float imageSizeWidth = referenceImageWidth * uniformScale;
        float imageSizeHeight = referenceImageHeight * uniformScale;

        float bottomMargin = 50f * uniformScale;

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