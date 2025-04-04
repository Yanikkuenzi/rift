
using System;
using System.Numerics;
using Rift.Loaders;
using SharpDX.MediaFoundation;

public class StatusBarComponent{
    public Vector3 Position;
    public Vector3 Scale;
    public int textureIndex;
    public bool IsActive;

    public Matrix4x4 GetTransform()
    {
        var pivot = new Vector3(0.0f, 1.0f, 0.0f); // center of the quad (adjust if needed)

        var toCenter = Matrix4x4.CreateTranslation(-pivot);
        var rotation =  Matrix4x4.CreateRotationY(MathF.PI / 2) * Matrix4x4.CreateRotationZ(MathF.PI / 2) ; // 90 degrees around Y
        var fromCenter = Matrix4x4.CreateTranslation(pivot);

        var rotateAroundCenter = toCenter * rotation * fromCenter;

        var scale = Matrix4x4.CreateScale(Scale);
        var translation = Matrix4x4.CreateTranslation(Position);

        // Final transform: Scale -> Rotate around center -> Translate
        return Matrix4x4.Transpose(rotateAroundCenter * scale  * translation);
    }

    public StatusBarComponent(Vector3 position, Vector3 scale, string textureName){
        IsActive = true;
        Position = position;
        Scale = scale;
        textureIndex = AssetLoader.Singleton.GetTextureArrayIndex(textureName);
    }

}
