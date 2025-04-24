﻿
using System.Collections.Generic;
using Rift.RenderSystem.Utils;
using Vortice.Mathematics;
using Vortice.Direct3D11;
using System;
using Vortice.DXGI;
using Rift.RenderSystem.Buffers;


class GBuffer : IDisposable{
    
    private  ID3D11RenderTargetView[] _renderTargetViews;
    private  ID3D11ShaderResourceView[] _shaderResourceViews;
    private  Texture2DDescription[] _texture2DDescriptions;
    private ID3D11DepthStencilView _depthStencil;

    private ID3D11ShaderResourceView _depthStencilSRV;
    private  Dictionary<string, int> _indices; 
    private int _size;
    public GBuffer(Texture2DDescription [] texture2DDescriptions, Dictionary<string, int> indices, int size){
        _indices = indices;
        _size = size;
        _texture2DDescriptions = texture2DDescriptions;
        _renderTargetViews = new ID3D11RenderTargetView[_size - 1];
        _shaderResourceViews = new ID3D11ShaderResourceView[_size - 1];
        ResetBuffer();
    }

    private void CreateBuffer(ID3D11Device device, uint Height, uint Width){
        for (int i = 0; i < _size - 1; i++){
            var texture2DDescription = _texture2DDescriptions[i];
            texture2DDescription.Height = Height;
            texture2DDescription.Width = Width;
            ID3D11Texture2D texture = device.CreateTexture2D(texture2DDescription);
            // if (_renderTargetViews[i] != null || _shaderResourceViews != null){
            //     throw new System.Exception("Must must clear resources before setting them");
            // }
            _renderTargetViews[i] = device.CreateRenderTargetView(texture);
            _shaderResourceViews[i] = device.CreateShaderResourceView(texture);
            texture.Release();
        }
        var depthDescription = _texture2DDescriptions[_size-1];
        depthDescription.Height = Height;
        depthDescription.Width = Width;

        ID3D11Texture2D depthStencilTexture = device.CreateTexture2D(depthDescription);

        var dsvDesc = new DepthStencilViewDescription
        {
            Format = Format.D24_UNorm_S8_UInt, // Compatible with R24G8_Typeless
            ViewDimension = DepthStencilViewDimension.Texture2D,
            Texture2D = new Texture2DDepthStencilView { MipSlice = 0 }
        };
        _depthStencil = device.CreateDepthStencilView(depthStencilTexture, dsvDesc);
        var srvDesc = new ShaderResourceViewDescription
        {
            Format = Format.R24_UNorm_X8_Typeless, // Compatible SRV format
            ViewDimension = Vortice.Direct3D.ShaderResourceViewDimension.Texture2D,
            Texture2D = new Texture2DShaderResourceView
            {
                MipLevels = 1,
                MostDetailedMip = 0
            }
        };
        
        _depthStencilSRV = device.CreateShaderResourceView(depthStencilTexture, srvDesc);
        depthStencilTexture.Release();

    }

    private void CleanBuffer(){
        for (int i = 0; i < _size - 1; i ++){
            _renderTargetViews[i]?.Release();
            _renderTargetViews[i] = null;

            _shaderResourceViews[i]?.Release();
            _shaderResourceViews[i] = null;
        }
        _depthStencil?.Release();
        _depthStencil = null;
    }

    public void ClearDepthStencil(ID3D11DeviceContext context, DepthStencilClearFlags flags = DepthStencilClearFlags.Depth){
        context.ClearDepthStencilView(_depthStencil, flags , 1.0f, 0);
    }
    public void ClearRenderTargets(ID3D11DeviceContext context, Color4 color){
        for (int i = 0; i < _size - 1; i ++){
            context.ClearRenderTargetView(_renderTargetViews[i], color);
        }
    }

    public void ClearRenderTargets(ID3D11DeviceContext context, string[] keys, Color4 color){
        foreach(string key in keys){
           ClearRenderTarget(context, key, color);
        }
    }

    public void ClearRenderTarget(ID3D11DeviceContext context, string key, Color4 color){
        if (!_indices.TryGetValue(key, out var index)){
            throw new KeyNotFoundException($"Did not find Render Target with key '{key}'");
        }
        context.ClearRenderTargetView(_renderTargetViews[index], color);
        
    }

    public ID3D11DepthStencilView GetDepthStencil(){
        return _depthStencil;
    }

    public ID3D11ShaderResourceView GetDepthStencilSRV(){
        return _depthStencilSRV;
    }

    public void PSSetShaderResources(ID3D11DeviceContext context, uint startSlot){
        context.PSSetShaderResources(startSlot, _shaderResourceViews);
    }

    public void PSSetShaderResource(ID3D11DeviceContext context, string key, uint slot){
        if (!_indices.TryGetValue(key, out var index)){
            throw new KeyNotFoundException($"No ShaderResource with key '{key}' found in GBuffer");
        }
        var resource = _shaderResourceViews[index]; 

        context.PSSetShaderResource(slot, resource);
    }

    public void SetRenderTargets(ID3D11DeviceContext context, string[] keys, bool useDepthStencil)
    {
        var targets = new ID3D11RenderTargetView[keys.Length];

        for (int i = 0; i < keys.Length; i++)
        {
            targets[i] = _renderTargetViews[_indices[keys[i]]];
        }
        if (useDepthStencil){
            context.OMSetRenderTargets((uint)keys.Length, targets, _depthStencil);
        }else{
            context.OMSetRenderTargets((uint)keys.Length, targets, null);
        }
    }

    public void SetRenderTargets(ID3D11DeviceContext context, bool useDepthStencil)
    {
        if (useDepthStencil){
            context.OMSetRenderTargets((uint)_size - 1, _renderTargetViews, _depthStencil);
        }else{
            context.OMSetRenderTargets((uint)_size-1, _renderTargetViews, null);
        }
    }

    public void ResetBuffer(){

        ID3D11Device device = DX11Params.Singleton.Device;
        uint Height = DX11Params.Singleton.Height;
        uint Width = DX11Params.Singleton.Width;

        CleanBuffer();
        CreateBuffer(device, Height, Width);
    }

    public void Dispose()
    
    {
        for (int i = 0; i < _size - 1; i ++){
            _renderTargetViews[i]?.Release();
            _renderTargetViews[i] = null;

            _shaderResourceViews[i]?.Release();
            _shaderResourceViews[i] = null;
        }
        _depthStencil?.Release();
        _depthStencil = null;
    }
}
