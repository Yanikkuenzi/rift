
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
    //public bool IsActive;


    // public float Scale {get; private set;}
    // public Vector3 Position {get; private set;}
    // public Matrix4x4 LocalTransform {get; private set;}

    // public float SpriteRotation;
    // public int SpriteSheetIndex {get; private set;}
    // public Vector2 SpriteIndex;
    // private Vector2 _spriteUVScale;

    public bool    IsActive       { get; private set; } = true;
    public float   Scale          { get; }
    public Vector3 Position       { get; }
    public Matrix4x4 LocalTransform { get; private set; }
    public float   SpriteRotation { get; }
    public Vector2 SpriteIndex;

    // store which sheet this bar uses:
    public string  SpriteSheetKey { get; }

    // UV‐scale loaded from TextureLoader
    private readonly Vector2 _spriteUVScale;
    private readonly Vector2 _spritePixelSize;

    public StatusBar(Vector3 position, float scale, string spriteSheetName, Vector2 spriteIndex, float spriteRotation = 0f){
        // IsActive = true;
        
        // Scale = scale;
        // Position = position;
        // SpriteSheetIndex = AssetLoader.Singleton.GetSpriteSheetArrayIndex(spriteSheetName);
        // _spriteUVScale = AssetLoader.Singleton.GetSpriteSheetArrayUVScale(spriteSheetName);
        // SpriteIndex = spriteIndex;
        // SpriteRotation = spriteRotation;
        // SetLocalTransform();

        Position        = position;
        Scale           = scale;
        SpriteSheetKey  = spriteSheetName;
        SpriteIndex     = spriteIndex;
        SpriteRotation  = spriteRotation;

        // grab the UV-scale (SpriteSize/ImgSize) from your loader
        _spriteUVScale = AssetLoader.Singleton.GetSpriteSheetUVScale(spriteSheetName);
        _spriteUVScale   = AssetLoader.Singleton.GetSpriteSheetUVScale(spriteSheetName);
       _spritePixelSize = AssetLoader.Singleton.GetSpriteSheetPixelSize(spriteSheetName);
        SetLocalTransform();
    }

    public void SetLocalTransform()
    {
        // var pivot = new Vector3(0.0f, 1.0f, 0.0f); 


        // var toCenter = Matrix4x4.CreateTranslation(-pivot);
        // var rotation =  Matrix4x4.CreateRotationY(MathF.PI / 2) * Matrix4x4.CreateRotationZ(MathF.PI / 2) ; 
        // var fromCenter = Matrix4x4.CreateTranslation(pivot);
        // var rotateAroundCenter =  toCenter  * rotation  * fromCenter ;

        // var normalized = Vector2.Normalize(_spriteUVScale);
        // var aspectScale = Matrix4x4.CreateScale(normalized.X, normalized.Y, 1.0f);

        // var scaleMat = Matrix4x4.CreateScale(Scale);
        // var translation = Matrix4x4.CreateTranslation(Position);

        // var newPivot =  Vector3.Transform(pivot, (rotateAroundCenter * aspectScale * scaleMat));
        // var toCenter2 = Matrix4x4.CreateTranslation(-newPivot);
        // var rotation2 =  Matrix4x4.CreateRotationZ(SpriteRotation) ; 
        // var fromCenter2 = Matrix4x4.CreateTranslation(newPivot);
        // var rotateAroundPivot =  toCenter2  * rotation2  * fromCenter2 ;


        // // Final transform: Scale -> Rotate around center -> Translate
        // LocalTransform = Matrix4x4.Transpose(  rotateAroundCenter * aspectScale*  scaleMat * rotateAroundPivot * translation);






        // pivot at top-center:
         var pivot = new Vector3(0,1,0);

         // move pivot to origin
         var toOrigin = Matrix4x4.CreateTranslation(-pivot);
         // billboard so it faces camera
         var billY = Matrix4x4.CreateRotationY(MathF.PI/2);
         var billZ = Matrix4x4.CreateRotationZ(MathF.PI/2);


        float aspect = _spritePixelSize.X / _spritePixelSize.Y;
        var scaleMat = Matrix4x4.CreateScale(Scale * aspect, Scale, 1f);

         // re‐pivot if you have spriteRotation
         var fromOrigin = Matrix4x4.CreateTranslation(pivot);
         var rotZ       = Matrix4x4.CreateRotationZ(SpriteRotation);
         var aroundP    = fromOrigin * rotZ * Matrix4x4.CreateTranslation(-pivot);

         // world translate
         var trans = Matrix4x4.CreateTranslation(Position);

        LocalTransform = Matrix4x4.Transpose(
            toOrigin
          * billY * billZ
          * scaleMat
          * aroundP
          * trans
        );



        // // pivot at top center
        // var pivot = new Vector3(0f, 1f, 0f);
        // var toC   = Matrix4x4.CreateTranslation(-pivot);
        // var rotY  = Matrix4x4.CreateRotationY(MathF.PI / 2);
        // var rotZ  = Matrix4x4.CreateRotationZ(MathF.PI / 2);
        // var aroundCenter = toC * rotY * rotZ * Matrix4x4.CreateTranslation(pivot);

        // // ***use raw UV-scale, do NOT normalize***
        // var aspectScale = Matrix4x4.CreateScale(_spriteUVScale.X, _spriteUVScale.Y, 1f);

        // var scaleM      = Matrix4x4.CreateScale(Scale);
        // var translation = Matrix4x4.CreateTranslation(Position);

        // // then apply any sprite‐rotation about the new pivot
        // var newPivot    = Vector3.Transform(pivot, aroundCenter * aspectScale * scaleM);
        // var toC2        = Matrix4x4.CreateTranslation(-newPivot);
        // var rot2        = Matrix4x4.CreateRotationZ(SpriteRotation);
        // var fromC2      = Matrix4x4.CreateTranslation(newPivot);
        // var aroundPivot = toC2 * rot2 * fromC2;

        // LocalTransform = Matrix4x4.Transpose(
        //     aroundCenter * aspectScale * scaleM * aroundPivot * translation
        // );

        // Pivot at the top center of a unit quad (0,1,0)
        // var pivot = new Vector3(0f, 1f, 0f);

        // // 1) Move pivot to origin
        // var toOrigin = Matrix4x4.CreateTranslation(-pivot);

        // // 2) Face the quad toward +Z (so it’s upright in the X-Y plane)
        // var billboard = Matrix4x4.CreateRotationY(MathF.PI / 2) *
        //                 Matrix4x4.CreateRotationZ(MathF.PI / 2);

        // // 3) Scale the unit quad by world-units:
        // //    - Use your `Scale` (how big you want it)
        // //    - Multiply by the raw sprite aspect (width/height)
        // //      so that width = Scale * (SpriteWidth/SheetWidth),
        // //      and height = Scale * (SpriteHeight/SheetHeight).
        // float worldW = Scale * _spriteUVScale.X;
        // float worldH = Scale * _spriteUVScale.Y;
        // var scaleMat = Matrix4x4.CreateScale(worldW, worldH, 1f);

        // // 4) If you have any per-sprite rotation around Z
        // var aroundPivot = 
        //     Matrix4x4.CreateTranslation(-pivot * new Vector3(worldW, worldH, 1f)) *
        //     Matrix4x4.CreateRotationZ(SpriteRotation) *
        //     Matrix4x4.CreateTranslation(pivot * new Vector3(worldW, worldH, 1f));

        // // 5) Finally translate into world space
        // var translation = Matrix4x4.CreateTranslation(Position);

        // // Compose: un-pivot → bill­board → scale → pivot‐rotation → world-translate
        // LocalTransform = Matrix4x4.Transpose(
        //     toOrigin
        //     * billboard
        //     * scaleMat
        //     * aroundPivot
        //     * translation
        // );
    }

}
