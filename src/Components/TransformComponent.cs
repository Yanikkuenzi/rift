using System.Numerics;

namespace Rift.Components
{
    public class TransformComponent
    {
        public Matrix4x4 WorldMatrix { get; private set; }

        public TransformComponent(Vector3 position, Matrix4x4 rotation, Vector3 scale)
        {
            WorldMatrix = Matrix4x4.Transpose(Matrix4x4.CreateScale(scale) * rotation * Matrix4x4.CreateTranslation(position));
        }
    }
}
