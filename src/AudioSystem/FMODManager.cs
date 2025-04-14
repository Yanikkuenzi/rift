using System;
using FMOD;
public class FMODExample
{
    private static FMOD.System coreSystem;
    
    public static void InitializeFMOD()
    {
        FMOD.Factory.System_Create(out coreSystem);
        coreSystem.init(32, INITFLAGS.NORMAL, IntPtr.Zero);
        
        // If you reach here without errors, FMOD is properly initialized
        Console.WriteLine("FMOD initialized successfully!");
    }
    
    public static void ReleaseFMOD()
    {
        coreSystem.release();
    }
}
