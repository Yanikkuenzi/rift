using System.Numerics;
using SharpDX.Direct3D11;
using Vortice.Mathematics;

namespace Rift.Components
{
    public class TransformComponent
    {

        public Vector3 Position { get; set; }
        public Quaternion Rotation { get; set; }
        public Vector3 Scale { get; set; }
        public Matrix4x4 WorldMatrix { get; private set; }

        public TransformComponent(Vector3 position, Matrix4x4 rotation, Vector3 scale)
        {
            Position = position;
            Rotation = Quaternion.CreateFromRotationMatrix(rotation);
            Scale = scale;
            WorldMatrix = Matrix4x4.Transpose(Matrix4x4.CreateScale(scale) * rotation * Matrix4x4.CreateTranslation(position));
        }

        public void Update(){
            WorldMatrix = Matrix4x4.Transpose(Matrix4x4.CreateScale(Scale) * Matrix4x4.CreateFromQuaternion(Rotation) * Matrix4x4.CreateTranslation(Position));
        }

        public void Update(Vector3 position){
            Position = position;
            Update();
        }
    }
}
