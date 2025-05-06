using System;
using System.Numerics;
using System.Runtime.InteropServices;
using DefaultEcs;
using DefaultEcs.System;
using Microsoft.Xna.Framework;
using Rift.Components;
using Rift.Components.Render;
using Rift.Loaders;
using Rift.RenderSystem.Utils;
using Vortice.Direct3D;
using Vortice.DXGI;
using Vortice.Direct3D11;
using Vector4 = System.Numerics.Vector4;
using Vector3 = System.Numerics.Vector3;
using System.Collections.Generic;
using MapMode = Vortice.Direct3D11.MapMode;

namespace GameLab.RenderSystem.Systems.DeferredRenderSystem.Extras
{
    [StructLayout(LayoutKind.Sequential)]
    public struct HaloBufferData
    {
        #region HaloObjectIDs
        public Vector4 HaloObjectIDs_0, HaloObjectIDs_1, HaloObjectIDs_2, HaloObjectIDs_3, HaloObjectIDs_4;
        public Vector4 HaloObjectIDs_5, HaloObjectIDs_6, HaloObjectIDs_7, HaloObjectIDs_8, HaloObjectIDs_9;
        public Vector4 HaloObjectIDs_10, HaloObjectIDs_11, HaloObjectIDs_12, HaloObjectIDs_13, HaloObjectIDs_14;
        public Vector4 HaloObjectIDs_15, HaloObjectIDs_16, HaloObjectIDs_17, HaloObjectIDs_18, HaloObjectIDs_19;
        public Vector4 HaloObjectIDs_20, HaloObjectIDs_21, HaloObjectIDs_22, HaloObjectIDs_23, HaloObjectIDs_24;
        public Vector4 HaloObjectIDs_25, HaloObjectIDs_26, HaloObjectIDs_27, HaloObjectIDs_28, HaloObjectIDs_29;
        public Vector4 HaloObjectIDs_30, HaloObjectIDs_31, HaloObjectIDs_32, HaloObjectIDs_33, HaloObjectIDs_34;
        public Vector4 HaloObjectIDs_35, HaloObjectIDs_36, HaloObjectIDs_37, HaloObjectIDs_38, HaloObjectIDs_39;
        public Vector4 HaloObjectIDs_40, HaloObjectIDs_41, HaloObjectIDs_42, HaloObjectIDs_43, HaloObjectIDs_44;
        public Vector4 HaloObjectIDs_45, HaloObjectIDs_46, HaloObjectIDs_47, HaloObjectIDs_48, HaloObjectIDs_49;
        public Vector4 HaloObjectIDs_50, HaloObjectIDs_51, HaloObjectIDs_52, HaloObjectIDs_53, HaloObjectIDs_54;
        public Vector4 HaloObjectIDs_55, HaloObjectIDs_56, HaloObjectIDs_57, HaloObjectIDs_58, HaloObjectIDs_59;
        public Vector4 HaloObjectIDs_60, HaloObjectIDs_61, HaloObjectIDs_62, HaloObjectIDs_63, HaloObjectIDs_64;
        public Vector4 HaloObjectIDs_65, HaloObjectIDs_66, HaloObjectIDs_67, HaloObjectIDs_68, HaloObjectIDs_69;
        public Vector4 HaloObjectIDs_70, HaloObjectIDs_71, HaloObjectIDs_72, HaloObjectIDs_73, HaloObjectIDs_74;
        public Vector4 HaloObjectIDs_75, HaloObjectIDs_76, HaloObjectIDs_77, HaloObjectIDs_78, HaloObjectIDs_79;
        public Vector4 HaloObjectIDs_80, HaloObjectIDs_81, HaloObjectIDs_82, HaloObjectIDs_83, HaloObjectIDs_84;
        public Vector4 HaloObjectIDs_85, HaloObjectIDs_86, HaloObjectIDs_87, HaloObjectIDs_88, HaloObjectIDs_89;
        public Vector4 HaloObjectIDs_90, HaloObjectIDs_91, HaloObjectIDs_92, HaloObjectIDs_93, HaloObjectIDs_94;
        public Vector4 HaloObjectIDs_95, HaloObjectIDs_96, HaloObjectIDs_97, HaloObjectIDs_98, HaloObjectIDs_99;
        #endregion
        
        #region HaloColors
        public Vector4 HaloColors_0, HaloColors_1, HaloColors_2, HaloColors_3, HaloColors_4;
        public Vector4 HaloColors_5, HaloColors_6, HaloColors_7, HaloColors_8, HaloColors_9;
        public Vector4 HaloColors_10, HaloColors_11, HaloColors_12, HaloColors_13, HaloColors_14;
        public Vector4 HaloColors_15, HaloColors_16, HaloColors_17, HaloColors_18, HaloColors_19;
        public Vector4 HaloColors_20, HaloColors_21, HaloColors_22, HaloColors_23, HaloColors_24;
        public Vector4 HaloColors_25, HaloColors_26, HaloColors_27, HaloColors_28, HaloColors_29;
        public Vector4 HaloColors_30, HaloColors_31, HaloColors_32, HaloColors_33, HaloColors_34;
        public Vector4 HaloColors_35, HaloColors_36, HaloColors_37, HaloColors_38, HaloColors_39;
        public Vector4 HaloColors_40, HaloColors_41, HaloColors_42, HaloColors_43, HaloColors_44;
        public Vector4 HaloColors_45, HaloColors_46, HaloColors_47, HaloColors_48, HaloColors_49;
        public Vector4 HaloColors_50, HaloColors_51, HaloColors_52, HaloColors_53, HaloColors_54;
        public Vector4 HaloColors_55, HaloColors_56, HaloColors_57, HaloColors_58, HaloColors_59;
        public Vector4 HaloColors_60, HaloColors_61, HaloColors_62, HaloColors_63, HaloColors_64;
        public Vector4 HaloColors_65, HaloColors_66, HaloColors_67, HaloColors_68, HaloColors_69;
        public Vector4 HaloColors_70, HaloColors_71, HaloColors_72, HaloColors_73, HaloColors_74;
        public Vector4 HaloColors_75, HaloColors_76, HaloColors_77, HaloColors_78, HaloColors_79;
        public Vector4 HaloColors_80, HaloColors_81, HaloColors_82, HaloColors_83, HaloColors_84;
        public Vector4 HaloColors_85, HaloColors_86, HaloColors_87, HaloColors_88, HaloColors_89;
        public Vector4 HaloColors_90, HaloColors_91, HaloColors_92, HaloColors_93, HaloColors_94;
        public Vector4 HaloColors_95, HaloColors_96, HaloColors_97, HaloColors_98, HaloColors_99;
        #endregion
        
        public int HaloCount;
        public float PaddingX;
        public float PaddingY;
        public float PaddingZ;
    }

    public class HaloRenderSystem : ISystem<GameTime>
    {
        private World _world;
        private const int MAX_HALOS = 100; 
        private HaloBufferData _bufferData;
        
        private Random _random;
        private float[] _flickerPhases;
        private float[] _flickerSpeeds;
        private Vector4[] _originalPositions;
        private Vector4[] _originalColors;
        private bool[] _flickerStates;
        private float _totalTime;
        
        private const float MIN_FLICKER_SPEED = 1.0f;
        private const float MAX_FLICKER_SPEED = 3.0f;
        private const float MIN_RADIUS_MODIFIER = 0.8f;
        private const float MAX_RADIUS_MODIFIER = 1.2f;
        private const float MIN_INTENSITY_MODIFIER = 0.7f;
        private const float MAX_INTENSITY_MODIFIER = 1.5f;
        
        public HaloRenderSystem(World world)
        {
            _world = world;
            
            _bufferData = new HaloBufferData
            {
                HaloCount = 0,
                PaddingX = 0,
                PaddingY = 0,
                PaddingZ = 0
            };
            
            _random = new Random();
            _flickerPhases = new float[MAX_HALOS];
            _flickerSpeeds = new float[MAX_HALOS];
            _originalPositions = new Vector4[MAX_HALOS];
            _originalColors = new Vector4[MAX_HALOS];
            _flickerStates = new bool[MAX_HALOS];
            _totalTime = 0.0f;
            
            for (int i = 0; i < MAX_HALOS; i++)
            {
                _flickerPhases[i] = (float)_random.NextDouble() * MathF.PI * 2.0f;
                _flickerSpeeds[i] = MIN_FLICKER_SPEED + (float)_random.NextDouble() * (MAX_FLICKER_SPEED - MIN_FLICKER_SPEED);
                
                SetHaloObjectID(i, Vector4.Zero);
                SetHaloColor(i, Vector4.Zero);
                _originalPositions[i] = Vector4.Zero;
                _originalColors[i] = Vector4.Zero;
                _flickerStates[i] = true;
            }
            
            ID3D11Device device = DX11Params.Singleton.Device;
            
            int bufferSize = Marshal.SizeOf<HaloBufferData>();
            
            var bufferDesc = new BufferDescription
            {
                ByteWidth = (uint)bufferSize,
                Usage = ResourceUsage.Dynamic,
                BindFlags = BindFlags.ConstantBuffer,
                CPUAccessFlags = CpuAccessFlags.Write,
                MiscFlags = ResourceOptionFlags.None,
                StructureByteStride = 0
            };
            
            BufferManager.Singleton.createConstantBuffer<HaloBufferData>(device, "HaloBuffer", bufferDesc);
            
            Logger.Maddie("HaloRenderSystem").Information($"Initialized with buffer size: {bufferSize} bytes, supporting {MAX_HALOS} halos");
        }
        
        public bool IsEnabled { get; set; } = true;
        public bool FlickerEnabled { get; set; } = true;
        
        public float FlickerAmount { get; set; } = 1.0f; 
        public float PulseSpeed { get; set; } = 1.0f;    
        
        public void Update(GameTime gameTime)
        {
            if (!IsEnabled)
                return;
            
            _totalTime += (float)gameTime.ElapsedGameTime.TotalSeconds * PulseSpeed;
            
            _bufferData.HaloCount = 0;
            
            var haloEntities = _world.GetEntities()
                .With<TransformComponent>()
                .With<HaloComponent>()
                .AsSet();
            
            foreach (var entity in haloEntities.GetEntities())
            {
                var transform = entity.Get<TransformComponent>();
                var halo = entity.Get<HaloComponent>();
                
                if (halo.IsEnabled && _bufferData.HaloCount < MAX_HALOS)
                {
                    Vector4 position = new Vector4(
                        transform.Position.X,
                        transform.Position.Y,
                        transform.Position.Z,
                        halo.Radius);  
                    Vector4 color = new Vector4(
                        halo.Color.X,
                        halo.Color.Y,
                        halo.Color.Z,
                        halo.Intensity); 
                    
                    _originalPositions[_bufferData.HaloCount] = position;
                    _originalColors[_bufferData.HaloCount] = color;
                    
                    _flickerStates[_bufferData.HaloCount] = halo.FlickerEnabled;
                    
                    _bufferData.HaloCount++;
                }
            }
            
            ApplyEffects();
            
            ID3D11DeviceContext context = DX11Params.Singleton.Context;
            
            try
            {
                BufferManager.Singleton.UpdateConstantBuffer(context, "HaloBuffer", _bufferData);
            }
            catch (Exception ex)
            {
            }
        }
        
        private void ApplyEffects()
        {
            for (int i = 0; i < _bufferData.HaloCount; i++)
            {
                if (_flickerStates[i] && FlickerEnabled)
                {
                    ApplyFlickerToHalo(i);
                }
                else
                {
                    SetHaloObjectID(i, _originalPositions[i]);
                    SetHaloColor(i, _originalColors[i]);
                }
            }
        }
        
        private void ApplyFlickerToHalo(int index)
        {
            float time = _totalTime * _flickerSpeeds[index];
            float flickerValue = MathF.Sin(time + _flickerPhases[index]) * 0.5f + 0.5f;
            
            float noiseAmount = 0.1f * ((float)_random.NextDouble() * 2.0f - 1.0f);
            flickerValue = MathF.Max(0, MathF.Min(1, flickerValue + noiseAmount * FlickerAmount));
            
            float radiusModifier = MIN_RADIUS_MODIFIER + flickerValue * (MAX_RADIUS_MODIFIER - MIN_RADIUS_MODIFIER);
            float intensityModifier = MIN_INTENSITY_MODIFIER + flickerValue * (MAX_INTENSITY_MODIFIER - MIN_INTENSITY_MODIFIER);
            
            Vector4 position = _originalPositions[index];
            Vector4 color = _originalColors[index];
            
            position.W *= radiusModifier;
            color.W *= intensityModifier;
            
            SetHaloObjectID(index, position);
            SetHaloColor(index, color);
        }
        
        private void SetHaloObjectID(int index, Vector4 value)
        {
            switch (index)
            {
                case 0: _bufferData.HaloObjectIDs_0 = value; break;
                case 1: _bufferData.HaloObjectIDs_1 = value; break;
                case 2: _bufferData.HaloObjectIDs_2 = value; break;
                case 3: _bufferData.HaloObjectIDs_3 = value; break;
                case 4: _bufferData.HaloObjectIDs_4 = value; break;
                case 5: _bufferData.HaloObjectIDs_5 = value; break;
                case 6: _bufferData.HaloObjectIDs_6 = value; break;
                case 7: _bufferData.HaloObjectIDs_7 = value; break;
                case 8: _bufferData.HaloObjectIDs_8 = value; break;
                case 9: _bufferData.HaloObjectIDs_9 = value; break;
                case 10: _bufferData.HaloObjectIDs_10 = value; break;
                case 11: _bufferData.HaloObjectIDs_11 = value; break;
                case 12: _bufferData.HaloObjectIDs_12 = value; break;
                case 13: _bufferData.HaloObjectIDs_13 = value; break;
                case 14: _bufferData.HaloObjectIDs_14 = value; break;
                case 15: _bufferData.HaloObjectIDs_15 = value; break;
                case 16: _bufferData.HaloObjectIDs_16 = value; break;
                case 17: _bufferData.HaloObjectIDs_17 = value; break;
                case 18: _bufferData.HaloObjectIDs_18 = value; break;
                case 19: _bufferData.HaloObjectIDs_19 = value; break;
                case 20: _bufferData.HaloObjectIDs_20 = value; break;
                case 21: _bufferData.HaloObjectIDs_21 = value; break;
                case 22: _bufferData.HaloObjectIDs_22 = value; break;
                case 23: _bufferData.HaloObjectIDs_23 = value; break;
                case 24: _bufferData.HaloObjectIDs_24 = value; break;
                case 25: _bufferData.HaloObjectIDs_25 = value; break;
                case 26: _bufferData.HaloObjectIDs_26 = value; break;
                case 27: _bufferData.HaloObjectIDs_27 = value; break;
                case 28: _bufferData.HaloObjectIDs_28 = value; break;
                case 29: _bufferData.HaloObjectIDs_29 = value; break;
                case 30: _bufferData.HaloObjectIDs_30 = value; break;
                case 31: _bufferData.HaloObjectIDs_31 = value; break;
                case 32: _bufferData.HaloObjectIDs_32 = value; break;
                case 33: _bufferData.HaloObjectIDs_33 = value; break;
                case 34: _bufferData.HaloObjectIDs_34 = value; break;
                case 35: _bufferData.HaloObjectIDs_35 = value; break;
                case 36: _bufferData.HaloObjectIDs_36 = value; break;
                case 37: _bufferData.HaloObjectIDs_37 = value; break;
                case 38: _bufferData.HaloObjectIDs_38 = value; break;
                case 39: _bufferData.HaloObjectIDs_39 = value; break;
                case 40: _bufferData.HaloObjectIDs_40 = value; break;
                case 41: _bufferData.HaloObjectIDs_41 = value; break;
                case 42: _bufferData.HaloObjectIDs_42 = value; break;
                case 43: _bufferData.HaloObjectIDs_43 = value; break;
                case 44: _bufferData.HaloObjectIDs_44 = value; break;
                case 45: _bufferData.HaloObjectIDs_45 = value; break;
                case 46: _bufferData.HaloObjectIDs_46 = value; break;
                case 47: _bufferData.HaloObjectIDs_47 = value; break;
                case 48: _bufferData.HaloObjectIDs_48 = value; break;
                case 49: _bufferData.HaloObjectIDs_49 = value; break;
                case 50: _bufferData.HaloObjectIDs_50 = value; break;
                case 51: _bufferData.HaloObjectIDs_51 = value; break;
                case 52: _bufferData.HaloObjectIDs_52 = value; break;
                case 53: _bufferData.HaloObjectIDs_53 = value; break;
                case 54: _bufferData.HaloObjectIDs_54 = value; break;
                case 55: _bufferData.HaloObjectIDs_55 = value; break;
                case 56: _bufferData.HaloObjectIDs_56 = value; break;
                case 57: _bufferData.HaloObjectIDs_57 = value; break;
                case 58: _bufferData.HaloObjectIDs_58 = value; break;
                case 59: _bufferData.HaloObjectIDs_59 = value; break;
                case 60: _bufferData.HaloObjectIDs_60 = value; break;
                case 61: _bufferData.HaloObjectIDs_61 = value; break;
                case 62: _bufferData.HaloObjectIDs_62 = value; break;
                case 63: _bufferData.HaloObjectIDs_63 = value; break;
                case 64: _bufferData.HaloObjectIDs_64 = value; break;
                case 65: _bufferData.HaloObjectIDs_65 = value; break;
                case 66: _bufferData.HaloObjectIDs_66 = value; break;
                case 67: _bufferData.HaloObjectIDs_67 = value; break;
                case 68: _bufferData.HaloObjectIDs_68 = value; break;
                case 69: _bufferData.HaloObjectIDs_69 = value; break;
                case 70: _bufferData.HaloObjectIDs_70 = value; break;
                case 71: _bufferData.HaloObjectIDs_71 = value; break;
                case 72: _bufferData.HaloObjectIDs_72 = value; break;
                case 73: _bufferData.HaloObjectIDs_73 = value; break;
                case 74: _bufferData.HaloObjectIDs_74 = value; break;
                case 75: _bufferData.HaloObjectIDs_75 = value; break;
                case 76: _bufferData.HaloObjectIDs_76 = value; break;
                case 77: _bufferData.HaloObjectIDs_77 = value; break;
                case 78: _bufferData.HaloObjectIDs_78 = value; break;
                case 79: _bufferData.HaloObjectIDs_79 = value; break;
                case 80: _bufferData.HaloObjectIDs_80 = value; break;
                case 81: _bufferData.HaloObjectIDs_81 = value; break;
                case 82: _bufferData.HaloObjectIDs_82 = value; break;
                case 83: _bufferData.HaloObjectIDs_83 = value; break;
                case 84: _bufferData.HaloObjectIDs_84 = value; break;
                case 85: _bufferData.HaloObjectIDs_85 = value; break;
                case 86: _bufferData.HaloObjectIDs_86 = value; break;
                case 87: _bufferData.HaloObjectIDs_87 = value; break;
                case 88: _bufferData.HaloObjectIDs_88 = value; break;
                case 89: _bufferData.HaloObjectIDs_89 = value; break;
                case 90: _bufferData.HaloObjectIDs_90 = value; break;
                case 91: _bufferData.HaloObjectIDs_91 = value; break;
                case 92: _bufferData.HaloObjectIDs_92 = value; break;
                case 93: _bufferData.HaloObjectIDs_93 = value; break;
                case 94: _bufferData.HaloObjectIDs_94 = value; break;
                case 95: _bufferData.HaloObjectIDs_95 = value; break;
                case 96: _bufferData.HaloObjectIDs_96 = value; break;
                case 97: _bufferData.HaloObjectIDs_97 = value; break;
                case 98: _bufferData.HaloObjectIDs_98 = value; break;
                case 99: _bufferData.HaloObjectIDs_99 = value; break;
            }
        }
        
        private void SetHaloColor(int index, Vector4 value)
        {
            switch (index)
            {
                case 0: _bufferData.HaloColors_0 = value; break;
                case 1: _bufferData.HaloColors_1 = value; break;
                case 2: _bufferData.HaloColors_2 = value; break;
                case 3: _bufferData.HaloColors_3 = value; break;
                case 4: _bufferData.HaloColors_4 = value; break;
                case 5: _bufferData.HaloColors_5 = value; break;
                case 6: _bufferData.HaloColors_6 = value; break;
                case 7: _bufferData.HaloColors_7 = value; break;
                case 8: _bufferData.HaloColors_8 = value; break;
                case 9: _bufferData.HaloColors_9 = value; break;
                case 10: _bufferData.HaloColors_10 = value; break;
                case 11: _bufferData.HaloColors_11 = value; break;
                case 12: _bufferData.HaloColors_12 = value; break;
                case 13: _bufferData.HaloColors_13 = value; break;
                case 14: _bufferData.HaloColors_14 = value; break;
                case 15: _bufferData.HaloColors_15 = value; break;
                case 16: _bufferData.HaloColors_16 = value; break;
                case 17: _bufferData.HaloColors_17 = value; break;
                case 18: _bufferData.HaloColors_18 = value; break;
                case 19: _bufferData.HaloColors_19 = value; break;
                case 20: _bufferData.HaloColors_20 = value; break;
                case 21: _bufferData.HaloColors_21 = value; break;
                case 22: _bufferData.HaloColors_22 = value; break;
                case 23: _bufferData.HaloColors_23 = value; break;
                case 24: _bufferData.HaloColors_24 = value; break;
                case 25: _bufferData.HaloColors_25 = value; break;
                case 26: _bufferData.HaloColors_26 = value; break;
                case 27: _bufferData.HaloColors_27 = value; break;
                case 28: _bufferData.HaloColors_28 = value; break;
                case 29: _bufferData.HaloColors_29 = value; break;
                case 30: _bufferData.HaloColors_30 = value; break;
                case 31: _bufferData.HaloColors_31 = value; break;
                case 32: _bufferData.HaloColors_32 = value; break;
                case 33: _bufferData.HaloColors_33 = value; break;
                case 34: _bufferData.HaloColors_34 = value; break;
                case 35: _bufferData.HaloColors_35 = value; break;
                case 36: _bufferData.HaloColors_36 = value; break;
                case 37: _bufferData.HaloColors_37 = value; break;
                case 38: _bufferData.HaloColors_38 = value; break;
                case 39: _bufferData.HaloColors_39 = value; break;
                case 40: _bufferData.HaloColors_40 = value; break;
                case 41: _bufferData.HaloColors_41 = value; break;
                case 42: _bufferData.HaloColors_42 = value; break;
                case 43: _bufferData.HaloColors_43 = value; break;
                case 44: _bufferData.HaloColors_44 = value; break;
                case 45: _bufferData.HaloColors_45 = value; break;
                case 46: _bufferData.HaloColors_46 = value; break;
                case 47: _bufferData.HaloColors_47 = value; break;
                case 48: _bufferData.HaloColors_48 = value; break;
                case 49: _bufferData.HaloColors_49 = value; break;
                case 50: _bufferData.HaloColors_50 = value; break;
                case 51: _bufferData.HaloColors_51 = value; break;
                case 52: _bufferData.HaloColors_52 = value; break;
                case 53: _bufferData.HaloColors_53 = value; break;
                case 54: _bufferData.HaloColors_54 = value; break;
                case 55: _bufferData.HaloColors_55 = value; break;
                case 56: _bufferData.HaloColors_56 = value; break;
                case 57: _bufferData.HaloColors_57 = value; break;
                case 58: _bufferData.HaloColors_58 = value; break;
                case 59: _bufferData.HaloColors_59 = value; break;
                case 60: _bufferData.HaloColors_60 = value; break;
                case 61: _bufferData.HaloColors_61 = value; break;
                case 62: _bufferData.HaloColors_62 = value; break;
                case 63: _bufferData.HaloColors_63 = value; break;
                case 64: _bufferData.HaloColors_64 = value; break;
                case 65: _bufferData.HaloColors_65 = value; break;
                case 66: _bufferData.HaloColors_66 = value; break;
                case 67: _bufferData.HaloColors_67 = value; break;
                case 68: _bufferData.HaloColors_68 = value; break;
                case 69: _bufferData.HaloColors_69 = value; break;
                case 70: _bufferData.HaloColors_70 = value; break;
                case 71: _bufferData.HaloColors_71 = value; break;
                case 72: _bufferData.HaloColors_72 = value; break;
                case 73: _bufferData.HaloColors_73 = value; break;
                case 74: _bufferData.HaloColors_74 = value; break;
                case 75: _bufferData.HaloColors_75 = value; break;
                case 76: _bufferData.HaloColors_76 = value; break;
                case 77: _bufferData.HaloColors_77 = value; break;
                case 78: _bufferData.HaloColors_78 = value; break;
                case 79: _bufferData.HaloColors_79 = value; break;
                case 80: _bufferData.HaloColors_80 = value; break;
                case 81: _bufferData.HaloColors_81 = value; break;
                case 82: _bufferData.HaloColors_82 = value; break;
                case 83: _bufferData.HaloColors_83 = value; break;
                case 84: _bufferData.HaloColors_84 = value; break;
                case 85: _bufferData.HaloColors_85 = value; break;
                case 86: _bufferData.HaloColors_86 = value; break;
                case 87: _bufferData.HaloColors_87 = value; break;
                case 88: _bufferData.HaloColors_88 = value; break;
                case 89: _bufferData.HaloColors_89 = value; break;
                case 90: _bufferData.HaloColors_90 = value; break;
                case 91: _bufferData.HaloColors_91 = value; break;
                case 92: _bufferData.HaloColors_92 = value; break;
                case 93: _bufferData.HaloColors_93 = value; break;
                case 94: _bufferData.HaloColors_94 = value; break;
                case 95: _bufferData.HaloColors_95 = value; break;
                case 96: _bufferData.HaloColors_96 = value; break;
                case 97: _bufferData.HaloColors_97 = value; break;
                case 98: _bufferData.HaloColors_98 = value; break;
                case 99: _bufferData.HaloColors_99 = value; break;
            }
        }
        
        public void Dispose()
        {
        }
    }
}