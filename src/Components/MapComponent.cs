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
        public RenderInstanceComponent _coalInstanceComponent;
        public RenderInstanceComponent _ironRenderInstanceComponent;
        public AssetLoader _assetLoader;


        public MapComponent(World world, PhysicsSimulation physicsSimulation, RenderInstanceComponent itemsInstanceComponent, RenderInstanceComponent coalInstanceComponent, RenderInstanceComponent ironRenderInstanceComponent)
        {
            _world = world;
            _physicsSimulation = physicsSimulation;
            _itemsInstanceComponent = itemsInstanceComponent;
            _coalInstanceComponent = coalInstanceComponent;
            _ironRenderInstanceComponent = ironRenderInstanceComponent;
        }

        public MapComponent(World world, PhysicsSimulation physicsSimulation, RenderInstanceComponent itemsInstanceComponent, RenderInstanceComponent coalInstanceComponent, RenderInstanceComponent ironRenderInstanceComponent, AssetLoader _AssetLoader)
        {
            _world = world;
            _physicsSimulation = physicsSimulation;
            _itemsInstanceComponent = itemsInstanceComponent;
            _coalInstanceComponent = coalInstanceComponent;
            _ironRenderInstanceComponent = ironRenderInstanceComponent;
            _assetLoader = _AssetLoader;
        }

    }
}