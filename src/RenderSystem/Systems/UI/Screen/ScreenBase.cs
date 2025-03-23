using Microsoft.Xna.Framework;

public abstract class ScreenBase{
    public bool IsActive { get; set; } = false; 

    public abstract void Draw(GameTime gameTime);

    public abstract void Update(GameTime gameTime);
    
}