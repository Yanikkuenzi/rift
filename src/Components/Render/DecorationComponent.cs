using System.Numerics;
using Rift.RenderSystem.Utils;
using Rift.Config;
using Matrix = System.Numerics.Matrix4x4;
using System;
using DefaultEcs;
using System.Windows.Forms;
using SharpDX.XAudio2;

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
            AddTorchesAlongPath((-GameConfig.Map.MapDepth + 5)/2f,0.5f, -(GameConfig.Map.MapWidth + 5) / 2f, 5, "RedFire", new Vector3(1.0f, 0.3f, 0.3f));
            AddTorchesAlongPath((-GameConfig.Map.MapDepth + 5)/2f , 0.5f, (GameConfig.Map.MapWidth + 5) / 2f, 5, "BlueFire", new Vector3(0.3f, 0.3f, 1.0f));
        }

        private void AddTorchesAlongPath(float startX, float y, float startZ, int count, string materialColor, Vector3 color)
        {
            float spacing = 7.0f;
    
            for (int i = 0; i < count; i++)
            {
                float x = startX + i * spacing;
        
                TransformComponent torchTransform = new TransformComponent(
                new Vector3(x, y + 4f, startZ),
                Matrix.Identity,
                new Vector3(1f)
            );
        
            RenderComponent torchRender = new RenderComponent("torch", "MatBlinn");
            RenderInstanceComponent torchInstance = new RenderInstanceComponent(torchRender, "Black");
        
            var torch = _world.CreateEntity();
            torch.Set(torchTransform);
            torch.Set(torchInstance);

            var renderKey = new RenderKeyComponent();
            renderKey.renderComponent = torchRender;
            torch.Set(renderKey);

            RenderComponent fireComp = new RenderComponent("fire", "MatBlinn");
            RenderInstanceComponent fireInstance = new RenderInstanceComponent(fireComp, materialColor);
            TransformComponent fireTransform = new TransformComponent(
                new Vector3(x, y + 5f, startZ),
                Matrix.Identity,
                new Vector3(0.7f));
            var fire = _world.CreateEntity();
            fire.Set(fireTransform);
            fire.Set(fireInstance);
            EntityFactory.SetHaloEffect(fire, true, color, 3.0f, 3.0f);

            var renderKey2 = new RenderKeyComponent();
            renderKey2.renderComponent = fireComp;
            fire.Set(renderKey2);
            
            }
        }

       public void AddCaveDecorations()
        {
            
            AddRockClusters();
            AddCaveFloor();
            //AddStalagmites();
            AddCornerBoulders();
            AddFountainHead();
            //AddGodHeads();
            //AddGravel();
            //AddGravelFloor();
        }

        public void AddStalagmites() {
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
            
            string[] stalagmiteMaterials = new string[]
            {
                "LightGrey",
                "MediumGrey",
                "DarkGrey",
                "CharcoalGrey",
                "Silver"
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
                    
                    string selectedMaterial = stalagmiteMaterials[random.Next(stalagmiteMaterials.Length)];
            
                    RenderComponent stalagmiteRender = new RenderComponent(selectedModel, "MatBlinn");
                    RenderInstanceComponent stalagmiteInstance = new RenderInstanceComponent(stalagmiteRender, selectedMaterial);
            
                    float scale = 0.3f + (float)random.NextDouble() * 2.5f;
            
                    float y = 18f;
                    
            
                    TransformComponent stalagmiteTransform = new TransformComponent(
                    new Vector3(z - 15 , y, x - 50),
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

        public void AddRockClusters()
        {
                float mapWidth = GameConfig.Map.MapDepth;
                float mapDepth = GameConfig.Map.MapWidth + 15;
                
                Console.WriteLine($"Map dimensions: Width={mapWidth}, Depth={mapDepth}");
                
                string[] rockModels = new string[]
                {
                    "caverock_cluster1",
                    "caverock_cluster2",
                    "caverock_cluster3"
                };
                
                string[] rockMaterials = new string[]
                {
                    "LightGrey",     
                    "MediumGrey",    
                    "DarkGrey", 
                    "CharcoalGrey",
                    "Silver"    
                };
                
                string[] colorMaterials;
        
                colorMaterials = new string[]
                {
                "VividBlue",      
                "ElectricBlue",   
                "MediumGrey",    
                "LightGrey",      
                "MediumGrey", 
                "GiantsOrange",
                "VividRed"        
                };
                
               
                
                Random random = new Random();
                
                int numberOfRocks = 5000; 
                
                float marginDistance = 5f;
                
                for (int i = 0; i < numberOfRocks; i++)
                {
                    float x, y, z;
                    float baseY = -5f;
                    float maxHeight = 12f;     
                    float rampDistance = 20f; 
                    
                    int wall = random.Next(4);
                    
                    switch (wall)
                    {
                        case 0: // Eats wall
                            x = (float)(random.NextDouble() * mapWidth) - mapWidth/2;    
                            z = -mapDepth/2 - marginDistance - random.Next(20); 
                            {
                                float dz = Math.Abs(z + mapDepth / 2 + marginDistance); 
                                float t = Math.Clamp(dz / rampDistance, 0f, 1f);
                                y = baseY + maxHeight * (t * t); 
                            }
                            break;
                        
                        case 1: // South wall -- in front !!
                            x = mapWidth/2f-1f + random.Next(3); 
                            z = (float)(random.NextDouble() * mapDepth) - mapDepth/2;
                            y = -7f;
                            break;
                        
                        case 2: // West wall
                            x = (float)(random.NextDouble() * mapWidth) - mapWidth/2;
                            z = mapDepth/2 + marginDistance + random.Next(20); 
                            {
                                float dz = Math.Abs(z - mapDepth / 2 - marginDistance);
                                float t = Math.Clamp(dz / rampDistance, 0f, 1f);
                                y = baseY + maxHeight * (t * t);
                            }
                            break;
                        case 3: // North wall
                        default:
                            x = -mapWidth/2 - marginDistance - random.Next(20); 
                            z = (float)(random.NextDouble() * mapDepth) - mapDepth/2;
                            {
                                float dx = Math.Abs(x + mapWidth / 2 + marginDistance);
                                float t = Math.Clamp(dx / rampDistance, 0f, 1f);
                                y = baseY + maxHeight * (t * t);
                            }
                            break;
                    }
                    
                    int modelIndex = random.Next(rockModels.Length);
                    string selectedModel = rockModels[modelIndex];
                    
                    string selectedMaterial;
                    
                    try
                    {
                        float normalizedX = 1.0f - (z + (mapWidth + 20) / 2f) / (mapWidth + 20);
                        normalizedX = Math.Clamp(normalizedX, 0f, 1f);
                        float scaled = normalizedX * (colorMaterials.Length - 1);
                        int baseIndex = (int)Math.Floor(scaled);
                        float frac = scaled - baseIndex;
                        
                        // color randomness at boundary
                        int colorIndex;
                        if (frac > 0.3f)
                        {
                            colorIndex = (Random.Shared.NextDouble() < 0.5) ? baseIndex : Math.Min(baseIndex + 1, colorMaterials.Length - 1);
                        }
                        else
                        {
                            colorIndex = baseIndex;
                        }

                        colorIndex = Math.Clamp(colorIndex, 0, colorMaterials.Length - 1);
                        selectedMaterial = colorMaterials[colorIndex];
                        }
                        
                    catch
                    {
                        selectedMaterial = "DarkGrey";
                        
                    }
                    
                    
                RenderComponent rockRender = new RenderComponent(selectedModel, "MatBlinn");
                RenderInstanceComponent rockInstance = new RenderInstanceComponent(rockRender, selectedMaterial);
                    
                float distFromCenter = Vector2.Distance(new Vector2(x, z), Vector2.Zero);
                float maxDistance = (float)Math.Sqrt(mapWidth * mapWidth + mapDepth * mapDepth) * 0.5f;
                float tScale = Math.Clamp(distFromCenter / maxDistance, 0f, 1f);
                float minScale = 0.1f;
                float maxScale = 1.2f;
                float finalScale = Math.Clamp(tScale*0.5f, minScale, maxScale);
                    
                float rotation = (float)(random.NextDouble() * Math.PI);
                    
                TransformComponent rockTransform = new TransformComponent(
                        new Vector3(x, y, z),
                        Matrix.CreateRotationY(rotation),
                        new Vector3(finalScale)
                );
                    
                var rock = _world.CreateEntity();
                rock.Set(rockTransform);
                rock.Set(rockInstance);
                var renderKey = new RenderKeyComponent();
                renderKey.renderComponent = rockRender;
                rock.Set(renderKey);    
            }
        }
        private void AddCaveFloor()
        {
            try
            {
                float mapWidth = GameConfig.Map.MapDepth + 40;
                float mapDepth = GameConfig.Map.MapWidth + 40;
                
                RenderComponent floorRender = new RenderComponent("cube", "MatBlinn");
                RenderInstanceComponent floorInstance = new RenderInstanceComponent(floorRender, "Black");
                
                float y = -10f;
                
                TransformComponent floorTransform = new TransformComponent(
                    new Vector3(0, y, 0),
                    Matrix.CreateRotationX((float)Math.PI/2), 
                    new Vector3(mapWidth, mapDepth, 1) 
                );
                
                var floor = _world.CreateEntity();
                floor.Set(floorTransform);
                floor.Set(floorInstance);
                
                var renderKey = new RenderKeyComponent();
                renderKey.renderComponent = floorRender;
                floor.Set(renderKey);
                
                Console.WriteLine("Cave floor added");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding cave floor: {ex.Message}");
            }
        }

        private void AddCornerBoulders()
        {
            float mapWidth = GameConfig.Map.MapDepth;
            float mapDepth = GameConfig.Map.MapWidth;

            float margin = 7f;

            Vector3 leftCorner = new Vector3(-mapWidth / 2 - margin, 0, mapDepth / 2 + margin + 4f);
            Vector3 rightCorner = new Vector3(-mapWidth / 2 - margin, 0, -mapDepth / 2 - margin - 4f);
            Vector3 leftCorner2 = new Vector3(-mapWidth / 2 - margin, 0, mapDepth / 2 + margin + 7f);
            Vector3 rightCorner2 = new Vector3(-mapWidth / 2 - margin + 3, 0, -mapDepth / 2 - margin - 8f);
            Vector3 bottomleftCorner = new Vector3(mapWidth / 2 + 2f , -3, mapDepth / 2 +  1f);
            Vector3 bottomrightCorner = new Vector3(mapWidth / 2 + 2f , -3, -mapDepth / 2 -  1f);

            RenderComponent leftBoulder = new RenderComponent("corner_rock2", "MatBlinn");
            RenderComponent rightBoulder = new RenderComponent("corner_rock1", "MatBlinn");
            RenderInstanceComponent leftInstance = new RenderInstanceComponent(leftBoulder, "VividBlue");
            RenderInstanceComponent rightInstance = new RenderInstanceComponent(rightBoulder, "VividRed");

            TransformComponent leftTransform = new TransformComponent(
                            leftCorner,
                            Matrix.Identity,
                            new Vector3(0.7f)
                        );
            TransformComponent rightTransform = new TransformComponent(
                            rightCorner,
                            Matrix.Identity,
                            new Vector3(0.7f)
                        );
            TransformComponent leftTransform2 = new TransformComponent(
                            leftCorner2,
                            Matrix.Identity,
                            new Vector3(0.5f)
                        );
            TransformComponent rightTransform2 = new TransformComponent(
                            rightCorner2,
                            Matrix.Identity,
                            new Vector3(0.5f)
                        );
            TransformComponent bottomLeftTransform = new TransformComponent(
                            bottomleftCorner,
                            Matrix.Identity,
                            new Vector3(0.5f)
                        );
            TransformComponent bottomRightTransform = new TransformComponent(
                            bottomrightCorner,
                            Matrix.Identity,
                            new Vector3(0.5f)
                        );
            var left = _world.CreateEntity();
            left.Set(leftTransform);
            left.Set(leftInstance);

            var left2 = _world.CreateEntity();
            left2.Set(leftTransform2);
            left2.Set(leftInstance);

            var bottomLeft = _world.CreateEntity();
            bottomLeft.Set(bottomLeftTransform);
            bottomLeft.Set(leftInstance);

            var renderKeyLeft = new RenderKeyComponent();
            renderKeyLeft.renderComponent = leftBoulder;
            left.Set(renderKeyLeft);

            var renderKeyLeft2 = new RenderKeyComponent();
            renderKeyLeft2.renderComponent = leftBoulder;
            left2.Set(renderKeyLeft2);

            var renderKeyLeftBottom = new RenderKeyComponent();
            renderKeyLeftBottom.renderComponent = leftBoulder;
            bottomLeft.Set(renderKeyLeftBottom);

            var right = _world.CreateEntity();
            right.Set(rightTransform);
            right.Set(rightInstance);

            var right2 = _world.CreateEntity();
            right2.Set(rightTransform2);
            right2.Set(rightInstance);

            var bottomRight = _world.CreateEntity();
            bottomRight.Set(bottomRightTransform);
            bottomRight.Set(rightInstance);

            var renderKeyRight = new RenderKeyComponent();
            renderKeyRight.renderComponent = rightBoulder;
            right.Set(renderKeyRight);

            var renderKeyRight2 = new RenderKeyComponent();
            renderKeyRight2.renderComponent = rightBoulder;
            right2.Set(renderKeyRight2);
            
            var renderKeyRightBottom = new RenderKeyComponent();
            renderKeyRightBottom.renderComponent = rightBoulder;
            bottomRight.Set(renderKeyRightBottom);

        }

        private void AddGodHeads() {
            float mapWidth = GameConfig.Map.MapDepth;

            float margin = 5.8f;

            Vector3 abyssosPos = new Vector3(-mapWidth/2f , 7f,+margin);
            Vector3 ignisPos = new Vector3(-mapWidth/2f , 7f, -margin);

            RenderComponent abyssosRenderComponentBoulder = new RenderComponent("ignis_head", "MatBlinn");
            RenderComponent abyssosWaterComponent = new RenderComponent("abyssos_water", "MatBlinn");
            RenderComponent ignisRenderComponent = new RenderComponent("ignis_head", "MatBlinn");
            RenderComponent ignisFlamesComponent = new RenderComponent("ignis_flames", "MatBlinn");
            RenderInstanceComponent abyssosInstance = new RenderInstanceComponent(abyssosRenderComponentBoulder, "Black");
            RenderInstanceComponent waterInstance = new RenderInstanceComponent(abyssosWaterComponent, "VividBlue");
            RenderInstanceComponent ignisInstance = new RenderInstanceComponent(ignisRenderComponent, "Black");
            RenderInstanceComponent flamesInstance = new RenderInstanceComponent(ignisFlamesComponent, "VividRed");

            TransformComponent leftTransform = new TransformComponent(
                            abyssosPos,
                            Matrix.Identity,
                            new Vector3(1f)
                        );
            TransformComponent rightTransform = new TransformComponent(
                            ignisPos,
                            Matrix.Identity,
                            new Vector3(1f)
                        );
            var left = _world.CreateEntity();
            left.Set(leftTransform);
            left.Set(abyssosInstance);
            var water = _world.CreateEntity();
            water.Set(leftTransform);
            water.Set(waterInstance);
            EntityFactory.SetHaloEffect(water, true, new Vector3(0.0f,0.3f,1.0f), 3.0f, 3.0f);
                        
            var renderKeyLeft = new RenderKeyComponent();
            renderKeyLeft.renderComponent = abyssosRenderComponentBoulder;
            left.Set(renderKeyLeft);
            var renderKeyWater = new RenderKeyComponent();
            renderKeyWater.renderComponent = abyssosWaterComponent;
            water.Set(renderKeyWater);

            var right = _world.CreateEntity();
            right.Set(rightTransform);
            right.Set(ignisInstance);
            var flames = _world.CreateEntity();
            flames.Set(rightTransform);
            flames.Set(flamesInstance);
            EntityFactory.SetHaloEffect(flames, true, new Vector3(1.0f,0.3f,0.0f), 3.0f, 3.0f);
                        
            var renderKeyRight = new RenderKeyComponent();
            renderKeyRight.renderComponent = ignisRenderComponent;
            right.Set(renderKeyRight);
            var renderKeyFlames = new RenderKeyComponent();
            renderKeyFlames.renderComponent = ignisFlamesComponent;
            flames.Set(renderKeyFlames);

        }

        private void AddFountainHead() {
            float mapWidth = GameConfig.Map.MapDepth;

            float margin = GameConfig.Area.MiddleAreaWidth/2f + 1;
            float depth_margin = 1f;// might wanna toggle medium or small map here and change the
            //float scaleFactorX = GameConfig.Map.MapDepth / 40f;

            Vector3 abyssosPos = new Vector3(-mapWidth/2f - depth_margin, 6.5f,+margin);
            Vector3 ignisPos = new Vector3(-mapWidth/2f - depth_margin , 6.5f, -margin);

            RenderComponent fountainHeadRender = new RenderComponent("fountain_head", "MatBlinn");
            RenderInstanceComponent fountainHeadInstance = new RenderInstanceComponent(fountainHeadRender, "DarkGrey");

            TransformComponent leftTransform = new TransformComponent(
                            abyssosPos,
                            Matrix.Identity,
                            new Vector3(4f)
                        );
            TransformComponent rightTransform = new TransformComponent(
                            ignisPos,
                            Matrix.Identity,
                            new Vector3(4f)
                        );
            var left = _world.CreateEntity();
            left.Set(leftTransform);
            left.Set(fountainHeadInstance);
            var water = _world.CreateEntity();
            water.Set(leftTransform);
            water.Set(fountainHeadInstance);

            var renderKeyLeft = new RenderKeyComponent();
            renderKeyLeft.renderComponent = fountainHeadRender;
            left.Set(renderKeyLeft);

            var right = _world.CreateEntity();
            right.Set(rightTransform);
            right.Set(fountainHeadInstance);
                        
            var renderKeyRight = new RenderKeyComponent();
            renderKeyRight.renderComponent = fountainHeadRender;
            right.Set(renderKeyRight);

        }
    
    }

    
}

     