using System.Numerics;
using Rift.RenderSystem.Utils;

namespace Rift.Components.Render
{
    public class PointLightComponent
    {
        public PointLightData LightData;

        public PointLightComponent(Vector3 position, Vector3 color, float intensity, float radius)
        {
            LightData = new PointLightData
            {
                Position = position,
                Color = color,
                Intensity = intensity,
                Radius = radius
            };
        }
    }
}
