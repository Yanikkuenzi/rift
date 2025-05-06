using DefaultEcs;

public class StunnedIndicatorComponent
{
    public Entity ParentEntity { get; set; }
    public float OffsetY { get; set; } = 2.0f;
    public float RotationSpeed { get; set; } = 1.0f; 
    
    public StunnedIndicatorComponent(Entity parentEntity)
    {
        ParentEntity = parentEntity;
    }
}