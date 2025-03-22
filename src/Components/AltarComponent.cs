// Leroy
namespace Rift.Components
{

    public class AltarComponent
    {
        public int FireProgress { get; private set; }
        public int WaterProgress { get; private set; }

        public AltarComponent(int fireProgress, int waterProgress)
        {
            FireProgress = fireProgress;
            WaterProgress = waterProgress;
        }

    }
}