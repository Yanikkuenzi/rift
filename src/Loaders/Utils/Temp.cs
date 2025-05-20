using System.Collections.Generic;
using System.Numerics;

using aiMesh = Assimp.Mesh;
using aiScene = Assimp.Scene;
using aiBone = Assimp.Bone;
using aiNode = Assimp.Node;
using aiAnimation = Assimp.Animation;
using aiNodeAnim = Assimp.NodeAnimationChannel;
using System.Windows.Forms.Design;
using System;
using Vortice.Mathematics;
using System.Linq;
using BepuPhysics.Trees;
using Assimp;
using System.Security.Cryptography.X509Certificates;
using System.Drawing.Drawing2D;
using Microsoft.Xna.Framework;
using Quaternion = System.Numerics.Quaternion;
using Vector3 = System.Numerics.Vector3;
using Vector4 = System.Numerics.Vector4;
using Vortice.Direct3D11;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

public class SceneInstance{
    List<MeshInstance> meshes;
}

public class BoneNode{
    public string Name;
    public int Index;
    public int Parent = -1;
    // public Matrix4x4 LocalScale = Matrix4x4.Identity;
    // public Matrix4x4 LocalPosition = Matrix4x4.Identity;
    // public Matrix4x4 LocalRotation = Matrix4x4.Identity;
    public Matrix4x4 LocalTransform = Matrix4x4.Identity;
    public Matrix4x4 BoneOffset = Matrix4x4.Identity;
    public List<int> Children = new();
}
