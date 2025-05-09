//Aimen

namespace Rift.Enums
{
    public enum Effects
    {
        FreezeRiver = 0,
        // Increase speed of the team triggering the effect
        IncreasePlayerSpeed = 1,
        // Decrease speed of the other team
        DecreasePlayerSpeed = 2,
        // Speed up crafting time by some factor
        IncreaseCraftingSpeed = 3,
        // Deduct points from the other team
        DeductPoints = 4,
        // Destroy all items in the other team's area
        // as well as items that are currently being carried
        // by the other team.
        // Exclude items that are currently being forged.
        DestroyItems = 5,
        // Switches left/right and up/down for the other team
        InvertControls = 6,
    }
}