namespace Rift.Components.Render
{
    public class RenderInstanceComponent
    {
        public RenderComponent RenderData;

        public int MaterialIndex = 0;
        public RenderInstanceComponent(){}
        public RenderInstanceComponent(RenderComponent renderComponent, int materialIndex){
            RenderData = renderComponent;
            MaterialIndex = materialIndex;
        }
    }
}
