
// using Microsoft.Xna.Framework.Input;
// using BepuPhysics;
// using MonoGame.Extended.ECS;
// using Rift.Components;
// using MonoGame.Extended.ECS.Systems;
// using Microsoft.Xna.Framework;
// using Vector3 = System.Numerics.Vector3;
// using Rift.Components.Render;
// using SharpDX.Win32;

// namespace Rift;
// public class ColorUpdateSystem : EntityUpdateSystem
// {
//     private ComponentMapper<TransformComponent> _transformMapper;
//     private ComponentMapper<RenderInstanceComponent> _renderInstanceMapper;

//     public ColorUpdateSystem()
//         : base(Aspect.All(typeof(TransformComponent), typeof(DynamicPhysicsComponent)))
//     {
//     }

//     public override void Initialize(IComponentMapperService mapperService)
//     {
//         _transformMapper = mapperService.GetMapper<TransformComponent>();
//         _renderInstanceMapper = mapperService.GetMapper<RenderInstanceComponent>();
//     }

//     public override void Update(GameTime gameTime)
//     {
//         var physicsSimulation = PhysicsSimulation.Singleton;

//         foreach (var entity in ActiveEntities)
//         {
//             var transform = _transformMapper.Get(entity);
//             var entities = physicsSimulation.GetAllNearbyEntitiesSphere(transform.Position, 2f, PhysicsObjectType.Item);
//             foreach (var nearbyEntity in entities)
//             {
//                 if (nearbyEntity.entityId == entity) continue;

//                 if (_renderInstanceMapper.Has(nearbyEntity.entityId))
//                 {
//                     var renderInstance = _renderInstanceMapper.Get(nearbyEntity.entityId);
//                     renderInstance.CurrentMaterialIndex = 0;
//                 }
//             }
//         }
//     }
// }


