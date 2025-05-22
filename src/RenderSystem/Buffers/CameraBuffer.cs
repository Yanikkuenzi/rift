using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Rift.RenderSystem.Utils;
using System;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using Vortice.Direct3D11;
using Vector2 = System.Numerics.Vector2;

using Vector3 = System.Numerics.Vector3;
using Vector4 = System.Numerics.Vector4;

namespace Rift.RenderSystem.Buffers
{
    public class CameraBuffer
    {

        private static CameraBuffer _instance;
        public static CameraBuffer Singleton
        {
            get
            {
                if (_instance == null)
                {
                    throw new System.Exception("CameraBuffer not Initialized");
                }
                return _instance;
            }
        }
        public static void Initialize(ID3D11Device device, float aspectRatio)
        {
            if (_instance != null)
            {
                throw new InvalidOperationException("CameraBuffer Is already Initialized");
            }
            _instance = new CameraBuffer(device, aspectRatio);
        }

        public Matrix4x4 WorldMatrix { get; private set; } = Matrix4x4.Identity;
        public Matrix4x4 ViewMatrix { get; private set; }
        public Matrix4x4 ProjectionMatrix { get; private set; }
        public Matrix4x4 ViewProjectionMatrix => ViewMatrix * ProjectionMatrix;
        public Matrix4x4 CameraWorldMatrix { get; private set; }

        public Vector3 CameraPosition { get; private set; } = new Vector3(30, 53, 0); // Initial position
        private Vector3 _cameraTarget = new Vector3(0, 0, 0);
        private Vector3 _cameraUp = Vector3.UnitY;
        public float _cameraSpeed {get; private set;} = 10.0f;

        private float _shakeIntensity = 0.7f;
        private float _shakeDuration = 1f;
        private float _shakeTimer = 1f; // in seconds

        private float _breathingTime = 0f;
        private float _breathingAmplitude = 0.2f;
        private float _breathingSpeed = 0.8f; // slower = more natural


        private bool _breathingEnabled = true;
        private bool _shakeEnabled = true;

        private Random _rng = new Random();

        private float _aspectRatio;
        public CameraBuffer(ID3D11Device device, float aspectRatio)
        {
            _aspectRatio = aspectRatio;
            InitializeConstantBuffer(device);
            InitializeCameraMatrices(aspectRatio);

            // DebugScreen.Singleton.Register("Camera Position", () => CameraPosition, v => CameraPosition = v);
            // DebugScreen.Singleton.Register("Camera Target", () => _cameraTarget, v => _cameraTarget = v);
            // DebugScreen.Singleton.Register("Camera Up", () => _cameraUp, v => _cameraUp = v);
        }

        private void InitializeCameraMatrices(float aspectRatio)
        {
            ViewMatrix = Matrix4x4.CreateLookAt(CameraPosition, _cameraTarget, _cameraUp);
            Matrix4x4.Invert(ViewMatrix, out var camWorld);
            CameraWorldMatrix = camWorld;

            ProjectionMatrix = Matrix4x4.CreatePerspectiveFieldOfView(
                (float)Math.PI / 4.0f,
                DX11Params.Singleton.AspectRatio,
                               0.1f,
                100f
            );

            WorldMatrix = Matrix4x4.Identity;

            //UpdateCameraBuffer(DX11Params.Singleton.Context);
        }

        public void UpdateCameraBuffer(GameTime gameTime, ID3D11DeviceContext context)
        {
            Vector3 finalCameraPosition = CameraPosition;


            if (_shakeEnabled)
            {
                if (_shakeTimer < _shakeDuration)
                {
                    float offsetX = ((float)_rng.NextDouble() * 2 - 1) * _shakeIntensity;
                    float offsetY = ((float)_rng.NextDouble() * 2 - 1) * _shakeIntensity;
                    float offsetZ = ((float)_rng.NextDouble() * 2 - 1) * _shakeIntensity;

                    finalCameraPosition += new Vector3(offsetX, offsetY, offsetZ);
                    _shakeTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
                }
            }


            if (_breathingEnabled)
            {
                _breathingTime += (float)gameTime.ElapsedGameTime.TotalSeconds;

                // Subtle sine wave offset
                float breatheOffsetX = (float)Math.Sin(_breathingTime * _breathingSpeed * 0.5f) * _breathingAmplitude;
                float breatheOffsetY = (float)Math.Sin(_breathingTime * _breathingSpeed) * _breathingAmplitude * 0.5f;
                float breatheOffsetZ = (float)Math.Cos(_breathingTime * _breathingSpeed * 0.75f) * _breathingAmplitude;


                finalCameraPosition += new Vector3(breatheOffsetX, breatheOffsetY, breatheOffsetZ);
            }



            ViewMatrix = Matrix4x4.CreateLookAt(finalCameraPosition, _cameraTarget, _cameraUp);
            Matrix4x4.Invert(ViewMatrix, out var camWorld);
            CameraWorldMatrix = camWorld;

            ProjectionMatrix = Matrix4x4.CreatePerspectiveFieldOfView(
                (float)Math.PI / 4.0f,
                DX11Params.Singleton.AspectRatio,
                0.1f,
                100f
            );

            Matrix4x4 viewProjection = Matrix4x4.Transpose(ViewMatrix * ProjectionMatrix);
            Matrix4x4 cameraWorld = Matrix4x4.Transpose(CameraWorldMatrix);

            BufferManager.Singleton.UpdateConstantBuffer(context, "cameraProjection", viewProjection);
            BufferManager.Singleton.UpdateConstantBuffer(context, "cameraWorld", cameraWorld);
            BufferManager.Singleton.UpdateConstantBuffer(context, "cameraPosition", new Vector4(finalCameraPosition, 0));
            Matrix4x4.Invert(ViewMatrix * ProjectionMatrix, out Matrix4x4 invViewProj);
            invViewProj = Matrix4x4.Transpose(invViewProj); // transpose for shader
            BufferManager.Singleton.UpdateConstantBuffer(context, "cameraInversProjection", invViewProj);
        }

        public void OnResolutionChanged()
        {
            _aspectRatio = (float)DX11Params.Singleton.Width / (float)DX11Params.Singleton.Height;
    
            ProjectionMatrix = Matrix4x4.CreatePerspectiveFieldOfView(
                (float)Math.PI / 4.0f,
                _aspectRatio,
                0.1f,
                100f
            );
    
            ViewMatrix = Matrix4x4.CreateLookAt(CameraPosition, _cameraTarget, _cameraUp);
            //ViewProjectionMatrix =  ViewMatrix * ProjectionMatrix;
            Matrix4x4.Invert(ViewMatrix, out var camWorld);
            CameraWorldMatrix = camWorld;
        }


        private void InitializeConstantBuffer(ID3D11Device device)
        {
            var bufferDesc = new BufferDescription
            {
                Usage = ResourceUsage.Dynamic,
                BindFlags = BindFlags.ConstantBuffer,
                CPUAccessFlags = CpuAccessFlags.Write,
                MiscFlags = ResourceOptionFlags.None,
                StructureByteStride = 0
            };

            BufferManager.Singleton.createConstantBuffer<Matrix4x4>(device, "cameraProjection", bufferDesc);
            BufferManager.Singleton.createConstantBuffer<Matrix4x4>(device, "cameraWorld", bufferDesc);
            BufferManager.Singleton.createConstantBuffer<Vector4>(device, "cameraPosition", bufferDesc); // bytewidth must be aligned
            BufferManager.Singleton.createConstantBuffer<Matrix4x4>(device, "cameraInversProjection", bufferDesc);
        }

        public void ShakeCameraEffect(float intensity, float duration)
        {
            _shakeIntensity = intensity;
            _shakeDuration = duration;
            _shakeTimer = 0f;
        }

    public void toggleBreathing(){
        _breathingEnabled = !_breathingEnabled;
    }

    public void toggleShake(){
        _shakeEnabled = !_shakeEnabled;
    }

    public void SetCameraUp(ref Vector3 cameraUp){
        _cameraUp = cameraUp;
    }

    public void SetCameraPosition(ref Vector3 position){
        CameraPosition = position;
    }

    public void SetCameraTarget(ref Vector3 target){
        _cameraTarget = target;
    }


    }
}
