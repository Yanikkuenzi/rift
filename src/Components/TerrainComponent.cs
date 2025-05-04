using Vector3 = System.Numerics.Vector3;


namespace Rift.Components
{

    public class TerrainComponent
    {
        public int TerrainType { get; set; } // 0 = Grass, 1 = Water, 2 = Fire, 3 = Earth
        public Vector3 Position { get; set; } // Position of the terrain in world space
        public Vector3 Scale { get; set; } // Size of the terrain in world space

        public TerrainComponent(Vector3 position, Vector3 scale, int terrainType = 0)
        {
            TerrainType = terrainType;
            Position = position;
            Scale = scale;
        }
    }
}