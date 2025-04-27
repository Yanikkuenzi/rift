using System;
using System.Numerics;
using Microsoft.VisualBasic.Logging;
using SharpDX.Direct3D11;
using Vortice.Mathematics;

namespace Rift.Components
{
    public class TransformComponent
    {

        private Vector3 _position;
        public Vector3 Position
        {
            get => _position;
            set
            {
                _position = value;
                if (Debug)
                {
                    Logger.Yanik("Transform").Information($"Transform position set to {_position}");
                }
            }
        }
        public Quaternion Rotation { get; set; }
        public Vector3 Scale { get; set; }
        public Vector3 Forward { get; set; }
        public Matrix4x4 WorldMatrix { get; private set; }
        public bool Debug = false;

        public Matrix4x4 NormalMatrix { get; private set; }
        public TransformComponent(Vector3 position, Matrix4x4 rotation, Vector3 scale)
        {
            Position = position;
            Rotation = Quaternion.CreateFromRotationMatrix(rotation);
            Scale = scale;

            Update();
        }

        public void Update()
        {

            UpdateWorldMatrix();
            UpdateNormalMatrix();
        }

        public void Update(Vector3 position)
        {
            Position = position;
            Update();
        }

        private void UpdateWorldMatrix()
        {
            Forward = ForwardDirection(Vector3.UnitZ, Rotation);
            WorldMatrix = Matrix4x4.Transpose(Matrix4x4.CreateScale(Scale) * Matrix4x4.CreateFromQuaternion(Rotation) * Matrix4x4.CreateTranslation(Position));
        }


        private void UpdateNormalMatrix()
        {
            Matrix4x4 model3x3 = WorldMatrix;
            model3x3.Translation = Vector3.Zero;

            Matrix4x4.Invert(model3x3, out var inverse);
            NormalMatrix = Matrix4x4.Transpose(inverse);
        }
        private static Vector3 ForwardDirection(Vector3 Axis, Quaternion Rotation)
        {
            Vector3 currentForward = Vector3.Transform(Axis, Rotation);
            currentForward = Vector3.Normalize(new Vector3(currentForward.X, 0, currentForward.Z));
            return currentForward;
        }

        public static Quaternion LookRotation(Vector3 forward, Vector3 up)
        {
            forward = Vector3.Normalize(forward);
            Vector3 right = Vector3.Normalize(Vector3.Cross(up, forward));
            up = Vector3.Cross(forward, right);

            var matrix = new Matrix4x4(
                right.X, right.Y, right.Z, 0f,
                up.X, up.Y, up.Z, 0f,
                forward.X, forward.Y, forward.Z, 0f,
                0f, 0f, 0f, 1f
            );

            return Quaternion.CreateFromRotationMatrix(matrix);
        }


    }
}
