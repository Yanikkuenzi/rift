using Rift.RenderSystem.Utils;

namespace Rift.Components;
public class MaterialComponent{

    public MaterialData MaterialData {get; private set;}
    public MaterialComponent(){
        MaterialData = new MaterialData();
    }

    public MaterialComponent(ref MaterialData materialData){
        MaterialData = materialData;
    }
}