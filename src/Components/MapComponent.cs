using MonoGame.Extended.ECS;
using Rift.Components.Render;

namespace Rift.Components
{
    public class MapComponent
    {
        public World _world;
        public RenderInstanceComponent _itemsInstanceComponent;
        public RenderInstanceComponent _monkeyInstanceComponent;
        public RenderInstanceComponent _icoRenderInstanceComponent;

        public float WIDTH;
        public float LENGTH;


        public MapComponent(World world, RenderInstanceComponent itemsInstanceComponent, RenderInstanceComponent monkeyInstanceComponent, RenderInstanceComponent icoRenderInstanceComponent)
        {
            _world = world;
            _itemsInstanceComponent = itemsInstanceComponent;
            _monkeyInstanceComponent = monkeyInstanceComponent;
            _icoRenderInstanceComponent = icoRenderInstanceComponent;
        }

    }
}