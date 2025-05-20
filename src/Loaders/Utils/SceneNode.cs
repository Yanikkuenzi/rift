using System.Collections.Generic;
using Vortice.Direct3D11;
using aiMesh = Assimp.Mesh;
using aiScene = Assimp.Scene;
class SceneNode{
    public List<MeshNode> Meshes;

    public SceneNode(ID3D11Device device, aiScene scene){
        Meshes = new();

        for (int i = 0; i < scene.MeshCount; i++){
            aiMesh mesh = scene.Meshes[i];
            MeshNode meshNode = new MeshNode(device, scene, i);
            Meshes.Add(meshNode);
        }
    }
}