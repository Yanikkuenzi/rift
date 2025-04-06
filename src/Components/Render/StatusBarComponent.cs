
using System;
using System.Collections.Generic;
using System.Numerics;
using Rift.Loaders;


public class StatusBarComponent {
    public List<StatusBar> StatusBars;

    public StatusBarComponent(List<StatusBar> statusBars){
        StatusBars = statusBars;
    }
}

public class StatusBar{
    public bool IsActive;


    public float Scale {get; private set;}
    public Vector3 Position {get; private set;}
    public Matrix4x4 LocalTransform {get; private set;}

    public float SpriteRotation;
    public int SpriteSheetIndex {get; private set;}
    public Vector2 SpriteIndex;
    private Vector2 _spriteUVScale;

    public StatusBar(Vector3 position, float scale, string spriteSheetName, Vector2 spriteIndex, float spriteRotation = 0f){
        IsActive = true;
        
        Scale = scale;
        Position = position;
        SpriteSheetIndex = AssetLoader.Singleton.GetSpriteSheetArrayIndex(spriteSheetName);
        _spriteUVScale = AssetLoader.Singleton.GetSpriteSheetArrayUVScale(spriteSheetName);
        SpriteIndex = spriteIndex;
        SpriteRotation = spriteRotation;
        SetLocalTransform();
    }

    private void SetLocalTransform()
    {
        var pivot = new Vector3(0.0f, 1.0f, 0.0f); 


        var toCenter = Matrix4x4.CreateTranslation(-pivot);
        var rotation =  Matrix4x4.CreateRotationY(MathF.PI / 2) * Matrix4x4.CreateRotationZ(MathF.PI / 2) ; 
        var fromCenter = Matrix4x4.CreateTranslation(pivot);
        var rotateAroundCenter =  toCenter  * rotation  * fromCenter ;

        var normalized = Vector2.Normalize(_spriteUVScale);
        var aspectScale = Matrix4x4.CreateScale(normalized.X, normalized.Y, 1.0f);

        var scaleMat = Matrix4x4.CreateScale(Scale);
        var translation = Matrix4x4.CreateTranslation(Position);

        var newPivot =  Vector3.Transform(pivot, (rotateAroundCenter * aspectScale * scaleMat));
        var toCenter2 = Matrix4x4.CreateTranslation(-newPivot);
        var rotation2 =  Matrix4x4.CreateRotationZ(SpriteRotation) ; 
        var fromCenter2 = Matrix4x4.CreateTranslation(newPivot);
        var rotateAroundPivot =  toCenter2  * rotation2  * fromCenter2 ;


        // Final transform: Scale -> Rotate around center -> Translate
        LocalTransform = Matrix4x4.Transpose(  rotateAroundCenter * aspectScale*  scaleMat * rotateAroundPivot * translation);
    }

}
