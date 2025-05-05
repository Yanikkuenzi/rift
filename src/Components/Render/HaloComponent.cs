using System.Collections.Generic;
using Microsoft.Xna.Framework;
using System.Numerics;
using DefaultEcs;
using Matrix = System.Numerics.Matrix4x4;
using Vector3 = System.Numerics.Vector3;

namespace Rift.Components.Render
{
    public class HaloComponent
    {
        public Vector3 Color;     
        public float Intensity;   
        public bool IsEnabled;     
        public float Radius;       
        
        public HaloComponent(Vector3 color, float intensity = 1.0f, float radius = 2.0f)
        {
            Color = color;
            Intensity = intensity;
            Radius = radius;
            IsEnabled = true;
        }
    }
}