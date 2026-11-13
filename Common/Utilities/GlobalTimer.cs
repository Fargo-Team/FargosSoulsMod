using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Utilities
{
    public class GlobalTimer : ModSystem
    {
        public static float Value = 0f;
        public override void PostUpdateEverything()
        {
            Value++;
        }
    }
}
