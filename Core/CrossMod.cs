using Terraria.ModLoader;

namespace FargowiltasSouls.Core
{
    public static class CrossMod
    {
        public static class SpiritReforged
        {
            public const string Name = "SpiritReforged";

            public static bool Loaded => ModLoader.HasMod(Name);

            public static Mod Mod => FargowiltasSouls.SpiritReforged;
        }

        public static class CalamityFables
        {
            public const string Name = "CalamityFables";

            public static bool Loaded => ModLoader.HasMod(Name);

            public static Mod Mod => FargowiltasSouls.CalamityFables;
        }
    }
}
