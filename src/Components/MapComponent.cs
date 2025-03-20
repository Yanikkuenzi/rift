using MonoGame.Extended.ECS;
using Rift.Components.Render;

namespace Rift.Components
{
    public class MapComponent
    {
        public World _world;
        public RenderInstanceComponent _itemsInstanceComponent;
        public RenderInstanceComponent _monkeyInstanceComponent;


        public MapComponent(World world, RenderInstanceComponent itemsInstanceComponent, RenderInstanceComponent monkeyInstanceComponent)
        {
            _world = world;
            _itemsInstanceComponent = itemsInstanceComponent;
            _monkeyInstanceComponent = monkeyInstanceComponent;
        }

    }
}