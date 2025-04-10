using Rift.Loaders;

namespace Rift.Components.Render
{
    public class RenderInstanceComponent
    {
        public RenderComponent RenderData;

        private int MaterialIndex = 0;
        public int CurrentMaterialIndex = 0;
        public bool IsVisible { get; set; } = true;

        public RenderInstanceComponent(){}
        public RenderInstanceComponent(RenderComponent renderComponent, string material){
            RenderData = renderComponent;

            MaterialIndex = AssetLoader.Singleton.GetMaterialIndex(material);
            CurrentMaterialIndex = MaterialIndex;
        }

        public void reset(){
            CurrentMaterialIndex = MaterialIndex;
        }

        public void changeMaterial(string material) {
            MaterialIndex = AssetLoader.Singleton.GetMaterialIndex(material);
            CurrentMaterialIndex = MaterialIndex;
        }
    }
}
