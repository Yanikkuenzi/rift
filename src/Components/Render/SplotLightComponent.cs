using System;
using System.Numerics;
using Rift.RenderSystem.Utils;


namespace Rift.Components.Render
{
    public class SpotLightComponent
    {
        public SpotLightData LightData;

        public SpotLightComponent(Vector3 position, Vector3 direction, Vector3 color, float angle, float range, float intensity)
        {
            LightData = new SpotLightData
            {
                Position = position,
                Direction = Vector3.Normalize(direction), // Ensure it's normalized
                Color = color,
                Angle = angle,
                Range = range,
                Intensity = intensity
            };
        }
    }
}
