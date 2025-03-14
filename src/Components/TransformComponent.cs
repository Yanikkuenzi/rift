﻿using System.Numerics;
namespace Rift.Components
{
    public class TransformComponent
    {
        public Vector3 Position { get; private set; }
        public Matrix4x4 Rotation { get; private set; }
        public Vector3 Scale { get; private set; }
        public Matrix4x4 WorldMatrix { get; private set; }

        public TransformComponent(Vector3 position, Matrix4x4 rotation, Vector3 scale)
        {
            Position = position;
            Rotation = rotation;
            Scale = scale;
            UpdateWorldMatrix();
        }

        public void Move(Vector3 diff)
        {
            Position += diff;
            UpdateWorldMatrix();
        }

        private void UpdateWorldMatrix()
        {
            WorldMatrix = Matrix4x4.Transpose(Matrix4x4.CreateScale(Scale) * Rotation * Matrix4x4.CreateTranslation(Position));
        }
    }
}
