
using DefaultEcs;

namespace Rift.Components
{
    public class CharacterComponent
    {
        public string Name { get; private set; }
        public Enums.Players Player { get; private set; }
        public int Speed { get; private set; }
        
        // Entity id of the item carried by the player
        public Entity? Item { get; set; }
        public Entity? Bomb { get; set; }
        public Enums.Teams Team { get; set; }

        public Entity? StunnedIndicator { get; set; } = null;

        public CharacterComponent(Enums.Players player, Enums.Teams team, string name, int speed)
        {
            Player = player;
            Team = team;
            Name = name;
            Speed = speed;
            Item = null;
            Bomb = null;
        }
    }
}