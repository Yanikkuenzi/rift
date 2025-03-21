using System.Numerics;
using Rift.Loaders;
using Rift.RenderSystem.Utils;
using Vortice.Direct3D11;

namespace Rift.Loaders;

public class AssetLoader{
    private readonly ModelLoader _modelLoader;
    private ShaderLoader _shaderLoader;
    private TextureLoader _textureLoader;

    private MaterialLoader _materialLoader;

    public AssetLoader(DX11Params dx11Params, string rootDirectory){
        _shaderLoader = new ShaderLoader(dx11Params.Device, rootDirectory);
        _modelLoader = new ModelLoader(dx11Params.Device, rootDirectory);
        _textureLoader = new TextureLoader(dx11Params.Device, rootDirectory);
        _materialLoader = new MaterialLoader(dx11Params, rootDirectory);
    }

    public ID3D11VertexShader GetVertexShader(string key) => _shaderLoader.GetVertexShader(key);
    public ID3D11InputLayout GetInputLayout(string key) => _shaderLoader.GetInputLayout(key);
    public ID3D11PixelShader GetPixelShader(string key) => _shaderLoader.GetPixelShader(key);
    public ID3D11ComputeShader GetComputeShader(string key) => _shaderLoader.GetComputeShader(key);
    public InputElementDescription[] GetInputLayoutDescription(string key) => _shaderLoader.GetInputLayoutDescription(key);
    public byte[] GetVertexShaderBytecode(string key) => _shaderLoader.GetVertexShaderBytecode(key);
    public byte[] GetPixelShaderBytecode(string key) => _shaderLoader.GetPixelShaderBytecode(key);
    public byte[] GetComputeShaderByteCode(string key) => _shaderLoader.GetComputeShaderByteCode(key);

    public ID3D11ShaderResourceView GetTextureShaderResourceView(string key) => _textureLoader.GetTextureShaderResourceView(key);

    public ID3D11Buffer GetVertexBuffer(string key) => _modelLoader.GetVertexBuffer(key);
    public ID3D11Buffer GetIndexBuffer(string key) => _modelLoader.GetIndexBuffer(key);
    public uint GetIndexCount(string key) => _modelLoader.GetIndexCount(key);
    public int[] GetFaceIndices(string key) => _modelLoader.GetFaceIndices(key);
    public Vector3[] GetVertices(string key) => _modelLoader.GetVertices(key);

    public ID3D11ShaderResourceView GetMaterialBuffer() => _materialLoader.GetMaterialBuffer();
    public int GetMaterialIndex(string key) => _materialLoader.GetMaterialIndex(key);
}