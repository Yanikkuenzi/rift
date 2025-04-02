// using System.Collections.Generic;
// using System.Numerics;
// using Assimp;
// using SharpDX.MediaFoundation.DirectX;


// public class SceneHeirarchy{

//     public string SceneName;

//     public string RootNode; 

//     private static int nodeCounter = 0;

//     public Dictionary<string, NodeAnimationChannel> AnimationChannels;

//     public Dictionary<string, SceneNode> SceneNodes;

//     public Dictionary<string, string> MeshToNode;




//     public Dictionary<string, List<string>> nodeToMesh;
//     public Dictionary<string, string> NodeToChannel;


//     public Dictionary<string, string> ChannelToNodes;

//     public Dictionary<string, string> AnimationToNodeChannel;
//     public Dictionary<string, double> AnimationToDuration;
//     public Dictionary<string, double> AnimationToTicksPerSecond;


//     public SceneHeirarchy(Scene scene, string sceneName){
//         SceneName = sceneName;
//     }

//     private string BuildNodeHeirarchy(Node node){
//         string nodeName = GetSceneNodeKey(nodeCounter);
//         nodeCounter +=1;

//         List<string> children = [];

//         foreach(var child in node.Children){
//             children.Add(BuildNodeHeirarchy(child));
//         }





//         return nodeName;
//     }


//     private string GetSceneNodeKey(int nodeIndex){
//         return GetSceneNodeKey(SceneName, nodeIndex);
//     }

//     private string GetSceneNodeAnimationChannelKey(int animationIndex, int channelIndex){
//         return GetSceneNodeAnimationChannelKey(SceneName, animationIndex, channelIndex);
//     }
//     private static string GetSceneNodeKey(string sceneName, int nodeIndex){
//         return $"{sceneName}_N{nodeIndex}";
//     }

//     private static string GetSceneNodeAnimationChannelKey(string sceneName, int animationIndex, int channelIndex){
//         return $"{sceneName}_A{animationIndex}_NC{channelIndex}";
//     }

// }

// public class SceneNode{

//     string Name; // Name of node
//     public Matrix4x4 BaseTransform;

//     public List<string> Children = new();

// }

// public class NodeData {

// }

// public class AnimationData{
//     List<string> NodeAnimationChannels;

//     double DurationInTicks;
//     double TicksPerSecond;
// }