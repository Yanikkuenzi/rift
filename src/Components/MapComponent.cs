// Aimen
namespace Rift.Components
{
    public class MapComponent
    {
        public string Name { get; private set; }
        public Enums.Players Player { get; private set; }
        public int Speed { get; private set; }

        public MapComponent(Enums.Players player, string name, int speed)
        {
            Player = player;
            Name = name;
            Speed = speed;
        }
    }
}