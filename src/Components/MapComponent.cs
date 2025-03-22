using MonoGame.Extended.ECS;
using Rift.Components.Render;

namespace Rift.Components
{
    public class MapComponent
    {
        public World _world;
        private PhysicsSimulation _physicsSimulation;
        public RenderInstanceComponent _itemsInstanceComponent;
        public RenderInstanceComponent _monkeyInstanceComponent;
        public RenderInstanceComponent _icoRenderInstanceComponent;


        public MapComponent(World world, PhysicsSimulation physicsSimulation, RenderInstanceComponent itemsInstanceComponent, RenderInstanceComponent monkeyInstanceComponent, RenderInstanceComponent icoRenderInstanceComponent)
        {
            _world = world;
            _physicsSimulation = physicsSimulation;
            _itemsInstanceComponent = itemsInstanceComponent;
            _monkeyInstanceComponent = monkeyInstanceComponent;
            _icoRenderInstanceComponent = icoRenderInstanceComponent;
        }

    }
}