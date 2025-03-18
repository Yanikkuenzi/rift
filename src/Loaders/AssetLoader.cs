using System.Numerics;
using Rift.Loaders;
using Rift.RenderSystem.Utils;
using Vortice.Direct3D11;

namespace Rift.Loaders;

public class AssetLoader{
    private readonly ModelLoader _modelLoader;
    private ShaderLoader _shaderLoader;
    private TextureLoader _textureLoader;

    public AssetLoader(DX11Params dx11Params, string rootDirectory){
        _shaderLoader = new ShaderLoader(dx11Params.Device, rootDirectory);
        _modelLoader = new ModelLoader(rootDirectory);
        _textureLoader = new TextureLoader(dx11Params.Device, rootDirectory);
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

    public Vector3 [] GetVertices(string key) => _modelLoader.GetVertices(key);
    public VertexData6[] GetVertexData(string key) => _modelLoader.GetVertexData(key);
    public VertexData5[] GetVertexData2s(string key) => _modelLoader.GetVertexData2(key);
    public uint[] GetIndices(string key) => _modelLoader.GetIndices(key);
}