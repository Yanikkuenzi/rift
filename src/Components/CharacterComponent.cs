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
        public int Bomb { get; set; }
        public Enums.Teams Team { get; private set; }

        public CharacterComponent(Enums.Players player, Enums.Teams team, string name, int speed)
        {
            Player = player;
            Team = team;
            Name = name;
            Speed = speed;
            Item = -1;
            Bomb = -1;
        }
    }
}