namespace Rift.Components
{
    public class CharacterComponent
    {
        public string Name { get; private set; }
        public Enums.Players Player { get; private set; }
        public int Speed { get; private set; }

        public CharacterComponent(Enums.Players player, string name, int speed)
        {
            Player = player;
            Name = name;
            Speed = speed;
        }
    }
}