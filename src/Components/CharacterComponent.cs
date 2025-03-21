using MonoGame.Extended.ECS;

namespace Rift.Components
{
    public class CharacterComponent
    {
        public string Name { get; private set; }
        public Enums.Players Player { get; private set; }
        public int Speed { get; private set; }
        
        // Entity id of the item carried by the player
        public int Item { get; set; }

        public CharacterComponent(Enums.Players player, string name, int speed)
        {
            Player = player;
            Name = name;
            Speed = speed;
            Item = -1;
        }
    }
}