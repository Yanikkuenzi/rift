using MonoGame.Extended.ECS;

namespace Rift.Components
{
    public class AreaComponent
    {
        public World _world;
        public Enums.Areas _area { get; private set; }
        private string[] _items;

        public AreaComponent(Enums.Areas area, World world)
        {
            _world = world;
            _area = area;
            _items = new string[0]; // will be replaced by a item list
        }
    }
}