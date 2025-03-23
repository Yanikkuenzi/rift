using MonoGame.Extended.ECS;
using Rift.Components.Render;
using Rift.Loaders;

namespace Rift.Components
{
    public class MapComponent
    {
        public World _world;
        public PhysicsSimulation _physicsSimulation;
        public RenderInstanceComponent _itemsInstanceComponent;
        public RenderInstanceComponent _monkeyInstanceComponent;
        public RenderInstanceComponent _icoRenderInstanceComponent;
        public AssetLoader _assetLoader;


        public MapComponent(World world, PhysicsSimulation physicsSimulation, RenderInstanceComponent itemsInstanceComponent, RenderInstanceComponent monkeyInstanceComponent, RenderInstanceComponent icoRenderInstanceComponent)
        {
            _world = world;
            _physicsSimulation = physicsSimulation;
            _itemsInstanceComponent = itemsInstanceComponent;
            _monkeyInstanceComponent = monkeyInstanceComponent;
            _icoRenderInstanceComponent = icoRenderInstanceComponent;
        }

        public MapComponent(World world, PhysicsSimulation physicsSimulation, RenderInstanceComponent itemsInstanceComponent, RenderInstanceComponent monkeyInstanceComponent, RenderInstanceComponent icoRenderInstanceComponent, AssetLoader _AssetLoader)
        {
            _world = world;
            _physicsSimulation = physicsSimulation;
            _itemsInstanceComponent = itemsInstanceComponent;
            _monkeyInstanceComponent = monkeyInstanceComponent;
            _icoRenderInstanceComponent = icoRenderInstanceComponent;
            _assetLoader = _AssetLoader;
        }

    }
}