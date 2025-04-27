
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
    public bool    IsActive       { get; private set; } = true;
    public float   Scale          { get; }
    public Vector3 Position       { get; }
    public Matrix4x4 LocalTransform { get; private set; }
    public float   SpriteRotation { get; }
    public Vector2 SpriteIndex;
    public bool Animate { get; set; } = false;

    // store which sheet this bar uses:
    public string  SpriteSheetKey { get; }

    // UV‐scale loaded from TextureLoader
    private readonly Vector2 _spriteUVScale;
    private readonly Vector2 _spritePixelSize;

    public StatusBar(Vector3 position, float scale, string spriteSheetName, Vector2 spriteIndex, bool animate, float spriteRotation = 0f){
        Position        = position;
        Scale           = scale;
        SpriteSheetKey  = spriteSheetName;
        SpriteIndex     = spriteIndex;
        SpriteRotation  = spriteRotation;
        Animate = animate;

        // grab the UV-scale (SpriteSize/ImgSize) from loader
        _spriteUVScale = AssetLoader.Singleton.GetSpriteSheetUVScale(spriteSheetName);
        _spriteUVScale   = AssetLoader.Singleton.GetSpriteSheetUVScale(spriteSheetName);
       _spritePixelSize = AssetLoader.Singleton.GetSpriteSheetPixelSize(spriteSheetName);
        SetLocalTransform();
    }

    public void SetLocalTransform()
    {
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
    }

}
