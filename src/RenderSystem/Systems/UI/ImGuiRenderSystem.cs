using System;
using System.Collections.Generic;
using System.Numerics;
using Vortice.DXGI;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.D3DCompiler;
using Vortice.Mathematics;
using ImGuiNET;
using ImDrawIdx = System.UInt16;
using Rift.RenderSystem.Utils;
using Rift.Loaders;
using Vortice;


namespace Rift.RenderSystem.Systems.UI
{


    class ImGuiRenderSystem
    {
        const int VertexConstantBufferSize = 16 * 4;

        DX11Params _dx11Params;
        ShaderLoader _shaderLoader;
        readonly BACKUP_DX11_STATE old = new BACKUP_DX11_STATE();

        ID3D11VertexShader _vertexShader;
        ID3D11PixelShader _pixelShader;
        ID3D11InputLayout _inputLayout;
        ID3D11Buffer _vertexBuffer;
        ID3D11Buffer _indexBuffer;
        int vertexBufferSize = 5000, indexBufferSize = 10000;



        ID3D11Buffer _constantBuffer;

        ID3D11BlendState _blendState;
        ID3D11RasterizerState _rasterizerState;
        ID3D11DepthStencilState _depthStencilState;

        ID3D11SamplerState _fontSampler;
        ID3D11ShaderResourceView _fontTextureView;
        private readonly Dictionary<IntPtr, ID3D11ShaderResourceView> textureResources = new Dictionary<IntPtr, ID3D11ShaderResourceView>();


        public ImGuiRenderSystem(DX11Params dx11Params, ShaderLoader shaderLoader)
        {

            _dx11Params = dx11Params;
            _shaderLoader = shaderLoader;

            var io = ImGui.GetIO();
            io.BackendFlags |= ImGuiBackendFlags.RendererHasVtxOffset;

            Init();


        }

        public unsafe void Draw(ImDrawDataPtr data)
        {
            // Avoid rendering when minimized
            if (data.DisplaySize.X <= 0.0f || data.DisplaySize.Y <= 0.0f)
                return;
            
            

            ID3D11DeviceContext ctx = _dx11Params.Context;

            if (_vertexBuffer == null || vertexBufferSize < data.TotalVtxCount)
            {
                _vertexBuffer?.Release();

                vertexBufferSize = data.TotalVtxCount + 5000;
                var desc = new BufferDescription(
                    (uint)(vertexBufferSize * sizeof(ImDrawVert)),
                    BindFlags.VertexBuffer,
                    ResourceUsage.Dynamic,
                    CpuAccessFlags.Write);
                _vertexBuffer = _dx11Params.Device.CreateBuffer(desc);
            }

            if (_indexBuffer == null || indexBufferSize < data.TotalIdxCount)
            {
                _indexBuffer?.Release();

                indexBufferSize = data.TotalIdxCount + 10000;

                var desc = new BufferDescription(
                    (uint)(indexBufferSize * sizeof(ImDrawIdx)),
                    BindFlags.IndexBuffer,
                    ResourceUsage.Dynamic,
                    CpuAccessFlags.Write);

                _indexBuffer = _dx11Params.Device.CreateBuffer(desc);
            }

            // Upload vertex/index data into a single contiguous GPU buffer
            var vertexResource = ctx.Map(_vertexBuffer, 0, MapMode.WriteDiscard, Vortice.Direct3D11.MapFlags.None);
            var indexResource = ctx.Map(_indexBuffer, 0, MapMode.WriteDiscard, Vortice.Direct3D11.MapFlags.None);
            var vertexResourcePointer = (ImDrawVert*)vertexResource.DataPointer;
            var indexResourcePointer = (ImDrawIdx*)indexResource.DataPointer;
            for (int n = 0; n < data.CmdListsCount; n++)
            {
                var cmdlList = data.CmdLists[n];

                var vertBytes = cmdlList.VtxBuffer.Size * sizeof(ImDrawVert);
                Buffer.MemoryCopy((void*)cmdlList.VtxBuffer.Data, vertexResourcePointer, vertBytes, vertBytes);

                var idxBytes = cmdlList.IdxBuffer.Size * sizeof(ImDrawIdx);
                Buffer.MemoryCopy((void*)cmdlList.IdxBuffer.Data, indexResourcePointer, idxBytes, idxBytes);

                vertexResourcePointer += cmdlList.VtxBuffer.Size;
                indexResourcePointer += cmdlList.IdxBuffer.Size;
            }
            ctx.Unmap(_vertexBuffer, 0);
            ctx.Unmap(_indexBuffer, 0);

            // Setup orthographic projection matrix into our constant buffer
            // Our visible imgui space lies from draw_data.DisplayPos (top left) to draw_data.DisplayPos+data_data.DisplaySize (bottom right). DisplayPos is (0,0) for single viewport apps.

            var constResource = ctx.Map(_constantBuffer, 0, MapMode.WriteDiscard, Vortice.Direct3D11.MapFlags.None);
            var span = constResource.AsSpan<float>(VertexConstantBufferSize);
            float L = data.DisplayPos.X;
            float R = data.DisplayPos.X + data.DisplaySize.X;
            float T = data.DisplayPos.Y;
            float B = data.DisplayPos.Y + data.DisplaySize.Y;
            float[] mvp =
            {
                    2.0f/(R-L),   0.0f,           0.0f,       0.0f,
                    0.0f,         2.0f/(T-B),     0.0f,       0.0f,
                    0.0f,         0.0f,           0.5f,       0.0f,
                    (R+L)/(L-R),  (T+B)/(B-T),    0.5f,       1.0f,
            };
            mvp.CopyTo(span);
            ctx.Unmap(_constantBuffer, 0);
            //BackupDX11State(ctx); // only required if imgui is injected + drawn on existing process.
            SetupRenderState(data, ctx);
            // Render command lists
            // (Because we merged all buffers into a single one, we maintain our own offset into them)
            int global_idx_offset = 0;
            int global_vtx_offset = 0;
            for (int n = 0; n < data.CmdListsCount; n++)
            {
                var cmdList = data.CmdLists[n];
                for (int i = 0; i < cmdList.CmdBuffer.Size; i++)
                {
                    var cmd = cmdList.CmdBuffer[i];
                    if (cmd.UserCallback != IntPtr.Zero)
                    {
                        throw new NotImplementedException("user callbacks not implemented");
                    }
                    else
                    {
                        ctx.RSSetScissorRect(
                            (int)cmd.ClipRect.X,
                            (int)cmd.ClipRect.Y,
                            (int)(cmd.ClipRect.Z - cmd.ClipRect.X),
                            (int)(cmd.ClipRect.W - cmd.ClipRect.Y));

                        if (textureResources.TryGetValue(cmd.GetTexID(), out var texture))
                        {
                            ctx.PSSetShaderResources(0, new[] { texture });
                        }

                        ctx.DrawIndexed((uint)cmd.ElemCount, (uint)(cmd.IdxOffset + global_idx_offset), (int)(cmd.VtxOffset + global_vtx_offset));
                    }
                }
                global_idx_offset += cmdList.IdxBuffer.Size;
                global_vtx_offset += cmdList.VtxBuffer.Size;
            }

            //RestoreDX11State(ctx); // only required if imgui is injected + drawn on existing process.
        }

        private void Init()
        {
            _vertexShader = _shaderLoader.GetVertexShader("ImGui");
            _pixelShader = _shaderLoader.GetPixelShader("ImGui");
            _inputLayout = _shaderLoader.GetInputLayout("ImGui");
            InitConstantBuffer();
            InitBlendState();
            InitRasterizerState();
            InitDepthStencilState();
            InitFontsTexture();

        }

        private void InitConstantBuffer()
        {
            var constBufferDesc = new BufferDescription(
                    VertexConstantBufferSize,
                    BindFlags.ConstantBuffer,
                    ResourceUsage.Dynamic,
                    CpuAccessFlags.Write);

            _constantBuffer = _dx11Params.Device.CreateBuffer(constBufferDesc);
        }

        private void InitBlendState()
        {
            var blendDesc = new BlendDescription
            {
                AlphaToCoverageEnable = false
            };

            blendDesc.RenderTarget[0] = new RenderTargetBlendDescription
            {
                BlendEnable= true,
                SourceBlend = Blend.SourceAlpha,
                DestinationBlend = Blend.InverseSourceAlpha,
                BlendOperation = BlendOperation.Add,
                SourceBlendAlpha = Blend.InverseSourceAlpha,
                DestinationBlendAlpha = Blend.Zero,
                BlendOperationAlpha = BlendOperation.Add,
                RenderTargetWriteMask = ColorWriteEnable.All
            };

            _blendState = _dx11Params.Device.CreateBlendState(blendDesc);

        }

        private void InitRasterizerState()
        {
            var rasterDesc = new RasterizerDescription(CullMode.None, FillMode.Solid)
            {
                MultisampleEnable = false,
                ScissorEnable = true
            };
            _rasterizerState = _dx11Params.Device.CreateRasterizerState(rasterDesc);
        }

        private void InitDepthStencilState()
        {

            var depthDesc = new DepthStencilDescription(false, DepthWriteMask.All, ComparisonFunction.Always);
            _depthStencilState = _dx11Params.Device.CreateDepthStencilState(depthDesc);
        }

        unsafe void InitFontsTexture()
        {
            var io = ImGui.GetIO();
            io.Fonts.GetTexDataAsRGBA32(out byte* pixels, out var width, out var height);
            var texDesc = new Texture2DDescription(Format.R8G8B8A8_UNorm, (uint)width, (uint)height, 1, 1);
            var subResource = new SubresourceData(pixels, texDesc.Width * 4);
            var texture = _dx11Params.Device.CreateTexture2D(texDesc, new[] { subResource });
            var resViewDesc = new ShaderResourceViewDescription(
                texture,
                ShaderResourceViewDimension.Texture2D,
                Format.R8G8B8A8_UNorm,
                0,
                texDesc.MipLevels);
            _fontTextureView = _dx11Params.Device.CreateShaderResourceView(texture, resViewDesc);
            texture.Release();

            io.Fonts.TexID = RegisterTexture(_fontTextureView);

            var samplerDesc = new SamplerDescription(
                Filter.MinMagMipLinear,
                TextureAddressMode.Wrap,
                TextureAddressMode.Wrap,
                TextureAddressMode.Wrap,
                0f,
                0,
                ComparisonFunction.Always,
                0f,
                0f);

            _fontSampler = _dx11Params.Device.CreateSamplerState(samplerDesc);
        }


        IntPtr RegisterTexture(ID3D11ShaderResourceView texture)
        {
            var imguiID = texture.NativePointer;
            textureResources.Add(imguiID, texture);

            return imguiID;
        }


        unsafe void SetupRenderState(ImDrawDataPtr drawData, ID3D11DeviceContext ctx)
        {
            var viewport = new Viewport(0f, 0f, drawData.DisplaySize.X, drawData.DisplaySize.Y, 0f, 1f);
            ctx.RSSetViewports(new[] { viewport });
            uint stride = (uint)sizeof(ImDrawVert);
            uint offset = 0;
            ctx.IASetInputLayout(_inputLayout);
            ctx.IASetVertexBuffers(0, 1, new[] { _vertexBuffer }, new[] { stride }, new[] { offset });
            ctx.IASetIndexBuffer(_indexBuffer, sizeof(ImDrawIdx) == 2 ? Format.R16_UInt : Format.R32_UInt, 0);
            ctx.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
            ctx.VSSetShader(_vertexShader);
            ctx.VSSetConstantBuffers(0, new[] { _constantBuffer });
            ctx.PSSetShader(_pixelShader);
            ctx.PSSetSamplers(0, new[] { _fontSampler });
            ctx.GSSetShader(null);
            ctx.HSSetShader(null);
            ctx.DSSetShader(null);
            ctx.CSSetShader(null);

            //ctx.OMSetBlendState(_blendState);


            //ctx.OMSetDepthStencilState(_depthStencilState);
            //ctx.RSSetState(_rasterizerState);
        }


        void BackupDX11State(ID3D11DeviceContext ctx)
        {
            old.ScissorRectsCount = ctx.RSGetScissorRects();
            if (old.ScissorRectsCount > 0)
            {
                ctx.RSGetScissorRects(ref old.ScissorRectsCount, old.ScissorRects);
            }

            old.ViewportsCount = ctx.RSGetViewports();
            if (old.ViewportsCount > 0)
            {
                ctx.RSGetScissorRects(ref old.ViewportsCount, old.ScissorRects);
            }

            old.RS = ctx.RSGetState();
            old.BlendState = ctx.OMGetBlendState(out old.BlendFactor, out old.SampleMask);
            ctx.OMGetDepthStencilState(out old.DepthStencilState, out old.StencilRef);
            ctx.PSGetShaderResources(0, old.PSShaderResource);
            ctx.PSGetSamplers(0, old.PSSampler);
            ctx.PSGetShader(out old.PS, old.PSInstances, ref old.PSInstancesCount);
            ctx.VSGetShader(out old.VS, old.VSInstances, ref old.VSInstancesCount);
            ctx.VSGetConstantBuffers(0, old.VSConstantBuffer);
            ctx.GSGetShader(out old.GS, old.GSInstances, ref old.GSInstancesCount);
            old.PrimitiveTopology = ctx.IAGetPrimitiveTopology();
            ctx.IAGetIndexBuffer(out old.IndexBuffer, out old.IndexBufferFormat, out old.IndexBufferOffset);
            ctx.IAGetVertexBuffers(0, 1, old.VertexBuffer, old.VertexBufferStride, old.VertexBufferOffset);
            old.InputLayout = ctx.IAGetInputLayout();
        }


        void RestoreDX11State(ID3D11DeviceContext ctx)
        {
            ctx.RSSetScissorRects(old.ScissorRects);
            ctx.RSSetViewports(old.Viewports);
            ctx.RSSetState(old.RS);
            old.RS?.Release();
            ctx.OMSetBlendState(old.BlendState, old.BlendFactor, old.SampleMask);
            //if (old.BlendState != null) old.BlendState.Release();
            ctx.OMSetDepthStencilState(old.DepthStencilState, old.StencilRef);
            old.DepthStencilState?.Release();
            ctx.PSSetShaderResources(0, old.PSShaderResource);
            old.PSShaderResource[0]?.Release();
            ctx.PSSetSamplers(0, old.PSSampler);
            old.PSSampler[0]?.Release();
            ctx.PSSetShader(old.PS, old.PSInstances, old.PSInstancesCount);
            old.PS?.Release();
            for (int i = 0; i < old.PSInstancesCount; i++) old.PSInstances[i]?.Release();
            ctx.VSSetShader(old.VS, old.VSInstances, old.VSInstancesCount);
            old.VS?.Release();
            ctx.VSSetConstantBuffers(0, old.VSConstantBuffer);
            old.VSConstantBuffer[0]?.Release();
            ctx.GSSetShader(old.GS, old.GSInstances, old.GSInstancesCount);
            for (int i = 0; i < old.VSInstancesCount; i++) old.VSInstances[i]?.Release();
            ctx.IASetPrimitiveTopology(old.PrimitiveTopology);
            ctx.IASetIndexBuffer(old.IndexBuffer, old.IndexBufferFormat, old.IndexBufferOffset);
            old.IndexBuffer?.Release();
            ctx.IASetVertexBuffers(0, 1, old.VertexBuffer, old.VertexBufferStride, old.VertexBufferOffset);
            old.VertexBuffer[0]?.Release();
            ctx.IASetInputLayout(old.InputLayout);
            old.InputLayout?.Release();
        }


        private class BACKUP_DX11_STATE
        {
            public uint ScissorRectsCount = 0, ViewportsCount = 0;
            public RawRect[] ScissorRects = new RawRect[16];
            public Viewport[] Viewports = new Viewport[16];
            public ID3D11RasterizerState RS = default;
            public ID3D11BlendState BlendState = default;
            public Color4 BlendFactor = default;
            public uint SampleMask = 0;
            public uint StencilRef = 0;
            public ID3D11DepthStencilState DepthStencilState = default;
            public ID3D11ShaderResourceView[] PSShaderResource = new ID3D11ShaderResourceView[1];
            public ID3D11SamplerState[] PSSampler = new ID3D11SamplerState[1];
            public ID3D11PixelShader PS = default;
            public ID3D11VertexShader VS = default;
            public ID3D11GeometryShader GS = default;
            public uint PSInstancesCount = 256, VSInstancesCount = 256, GSInstancesCount = 256;
            public ID3D11ClassInstance[] PSInstances = new ID3D11ClassInstance[256];
            public ID3D11ClassInstance[] VSInstances = new ID3D11ClassInstance[256];
            public ID3D11ClassInstance[] GSInstances = new ID3D11ClassInstance[256];
            public PrimitiveTopology PrimitiveTopology = 0;
            public ID3D11Buffer IndexBuffer = default;
            public ID3D11Buffer[] VertexBuffer = new ID3D11Buffer[1], VSConstantBuffer = new ID3D11Buffer[1];
            public uint IndexBufferOffset = 0;
            public uint[] VertexBufferStride = new uint[1], VertexBufferOffset = new uint[1];
            public Format IndexBufferFormat = 0;
            public ID3D11InputLayout InputLayout = default;
        }

    }
}
