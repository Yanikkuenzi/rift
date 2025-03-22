using MonoGame.Extended.ECS;

namespace Rift.Components
{
    public class AreaComponent
    {
        public World _world;
        public Enums.Areas _area { get; private set; }
        public ItemComponent[] _items;

        public AreaComponent(Enums.Areas area, World world)
        {
            _world = world;
            _area = area;
            _items = []; // will be replaced by a item list
        }
    }
}