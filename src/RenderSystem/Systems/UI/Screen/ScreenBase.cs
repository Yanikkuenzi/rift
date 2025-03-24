using Microsoft.Xna.Framework;
using MonoGame.Extended.ECS;
using MonoGame.Extended.ECS.Systems;

public abstract class IScreenBase {


    public bool IsActive = false;

    public abstract void Draw(GameTime gameTime);

    public abstract void Update(GameTime gameTime);

}