using System.Numerics;

namespace Rift.RenderSystem.Utils
{
    public struct SpotLightData
    {
        public Vector3 Position;
        public float Range;
        public Vector3 Direction;
        public float Angle;
        public Vector3 Color;
        public float Intensity;

        public SpotLightData(Vector3 position, float range, Vector3 direction, float angle, Vector3 color, float intensity)
        {
            Position = position;
            Range = range;
            Direction = Vector3.Normalize(direction);
            Angle = angle;
            Color = color;
            Intensity = intensity;
        }
    }
}
