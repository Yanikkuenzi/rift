namespace Rift.Components.Render
{
    public class RenderInstanceComponent
    {
        public RenderComponent RenderData;

        private int MaterialIndex = 0;
        public int CurrentMaterialIndex = 0;
        public RenderInstanceComponent(){}
        public RenderInstanceComponent(RenderComponent renderComponent, int materialIndex){
            RenderData = renderComponent;
            MaterialIndex = materialIndex;
            CurrentMaterialIndex = materialIndex;
        }

        public void reset(){
            CurrentMaterialIndex = MaterialIndex;
        }
    }
}
