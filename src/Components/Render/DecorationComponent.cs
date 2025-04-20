using System.Numerics;
using Rift.RenderSystem.Utils;
using Rift.Config;
using Matrix = System.Numerics.Matrix4x4;
using System;
using DefaultEcs;

namespace Rift.Components.Render
{
    public class DecorationComponent {

        private static DecorationComponent _instance;
        
        private static World _world;

        public static DecorationComponent Singleton{
            get{
                if (_instance == null){
                    throw new System.Exception("Decoration Component not Initialized");
                }
            return _instance;
            }
        }


        public static void Initialize(){
            if (_instance != null){
                throw new InvalidOperationException("Decoration Component Is already Initialized");
            }
            _instance = new DecorationComponent();
        }

        public static void InitializeWorld(World world)
        {
            _world = world;
        }

        public void AddTorchesAndDecoration() {

            AddTorchesAlongPath((-GameConfig.Map.MapDepth+ 7)/2f, 1f, -(GameConfig.Map.MapWidth + 5) / 2f, 5, "RedFire");
            AddTorchesAlongPath((-GameConfig.Map.MapDepth + 7)/2f , 1f, (GameConfig.Map.MapWidth + 5) / 2f, 5, "BlueFire");
        }

        private void AddTorchesAlongPath(float startX, float y, float startZ, int count, string materialColor)
        {
            float spacing = 7.0f;
    
            for (int i = 0; i < count; i++)
            {
                float x = startX + i * spacing;
        
                TransformComponent torchTransform = new TransformComponent(
                new Vector3(x, y, startZ),
                Matrix.Identity,
                new Vector3(1f)
            );
        
            RenderComponent torchRender = new RenderComponent("torch", "MatBlinn");
            RenderInstanceComponent torchInstance = new RenderInstanceComponent(torchRender, "Silver");
        
            var torch = _world.CreateEntity();
            torch.Set(torchTransform);
            torch.Set(torchInstance);

            var renderKey = new RenderKeyComponent();
            renderKey.renderComponent = torchRender;
            torch.Set(renderKey);

            RenderComponent fireComp = new RenderComponent("fire", "MatBlinn");
            RenderInstanceComponent fireInstance = new RenderInstanceComponent(fireComp, materialColor);
            TransformComponent fireTransform = new TransformComponent(
                new Vector3(x, y + 1f, startZ),
                Matrix.Identity,
                new Vector3(0.7f));
            var fire = _world.CreateEntity();
            fire.Set(fireTransform);
            fire.Set(fireInstance);

            var renderKey2 = new RenderKeyComponent();
            renderKey2.renderComponent = fireComp;
            fire.Set(renderKey2);
            
            }
        }

       public void AddCaveDecorations()
        {
            const int DEPTH = 10;
            const int WIDTH = 60;
   
            string[] stalagmiteModels = new string[]
            {
                "stalagmite_high1",
                "stalagmite_high2",
                "stalagmite_high3",
                "stalagmite_high4",
                "stalagmite_high5"
            };
   
            Random random = new Random();
    
            int numberOfRows = 3;
            int stalagmitesPerRow = 35;
    
            float rowSpacing = DEPTH / (numberOfRows + 1);
    
            for (int row = 0; row < numberOfRows; row++)
            {
                float rowZ = -DEPTH + (row + 1) * rowSpacing;
        
                for (int i = 0; i < stalagmitesPerRow; i++)
                {
                    float spacing = (2 * WIDTH) / (stalagmitesPerRow + 1);
                    float x = (i + 1) * spacing;
            
                    x += (float)(random.NextDouble() * 2 - 1); 
                    float z = (float)(random.NextDouble() * 2 - 1); 
            
                    string selectedModel = stalagmiteModels[random.Next(stalagmiteModels.Length)];
            
                    RenderComponent stalagmiteRender = new RenderComponent(selectedModel, "MatBlinn");
                    RenderInstanceComponent stalagmiteInstance = new RenderInstanceComponent(stalagmiteRender, "Silver");
            
                    float scale = 0.3f + (float)random.NextDouble() * 2.5f;
            
                    float y = 18.5f;
            
                    TransformComponent stalagmiteTransform = new TransformComponent(
                    new Vector3(z -15 , y, x - 50),
                    Matrix.CreateRotationY((float)random.NextDouble() * 2 * (float)Math.PI),
                    new Vector3(scale, scale, scale)
                    );
            
                    var stalagmite = _world.CreateEntity();
                    stalagmite.Set(stalagmiteTransform);
                    stalagmite.Set(stalagmiteInstance);
                    var renderKey = new RenderKeyComponent();
                    renderKey.renderComponent = stalagmiteRender;
                    stalagmite.Set(renderKey);
                    
                }
            }
        }
    
    }
    
}