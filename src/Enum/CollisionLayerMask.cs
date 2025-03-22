using System;

[Flags]
public enum CollisionLayerMask : uint
{
    None        = 0,
    Default     = 1 << 0,
    Character   = 1 << 1,
    Item        = 1 << 2,
    Environment = 1 << 3,
    Sensor      = 1 << 4,
    // Add more as needed
    All         = uint.MaxValue
}
