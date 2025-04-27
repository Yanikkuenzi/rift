using System;
using DefaultEcs;
using Rift.Components;
using Rift.UpdateSystem.Systems;
using Vector3 = System.Numerics.Vector3;
using Matrix = System.Numerics.Matrix4x4;
using Rift.Components.Render;
using BepuPhysics.Collidables;



namespace Rift.UpdateSystem.Systems{}
public class TutorialServices {

    private static TutorialServices _instance;



    public static void Initialize(AreaSystem areaSystem, World world){
        if (_instance != null){
            throw new InvalidOperationException("TutorialState Is already Initialized");
        }
        _instance = new TutorialServices(areaSystem, world);
    }

    public static TutorialServices Singleton{
        get{
            if (_instance == null){
                throw new System.Exception("PhysicsSimulation not Initialized");
            }
            return _instance;
        }
    }
    private EntitySet _arenaEntities;
    private AreaSystem _areaSystem;

    private World _world;
     private TutorialServices(AreaSystem areaSystem, World world)
    {
        _arenaEntities = world.GetEntities()
                        .With<AreaComponent>()
                        .AsSet();
        _areaSystem = areaSystem;
        _world = world;
    }

    public static void InitializeMovement(){

        

    }

    public static void InitializeItemInteraction(){
        foreach (var entity in _instance._arenaEntities.GetEntities())
        {
            var area = entity.Get<AreaComponent>();
            if (area._area_type == Rift.Enums.Areas.Middle)
            {
                continue;
            }
            
            
            _instance._areaSystem.SpawnItem(Rift.Enums.ItemTypes.Coal, area, new Random());
            _instance._areaSystem.SpawnItem(Rift.Enums.ItemTypes.Coal, area, new Random());
            _instance._areaSystem.SpawnItem(Rift.Enums.ItemTypes.Iron, area, new Random());
            _instance._areaSystem.SpawnItem(Rift.Enums.ItemTypes.Iron, area, new Random());
            _instance._areaSystem.SpawnItem(Rift.Enums.ItemTypes.CrystalWeak, area, new Random());
            _instance._areaSystem.SpawnItem(Rift.Enums.ItemTypes.CrystalStrong, area, new Random());   
        }

    }

    public static void InitializeForgeInteraction(){

    }

    public static void InitializeCraftingInteraction(){

    }
    
    public static void InitializeBombsInteraction(){
       

    }

    public static void InitializeRiverBombsInteraction(){

    }

    public static void InitializeAltarInteraction(){

    }

    
    

}
