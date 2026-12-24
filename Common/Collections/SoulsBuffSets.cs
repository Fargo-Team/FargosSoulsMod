using ReLogic.Reflection;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Collections
{
    internal class SoulsBuffSets
    {
        public static bool[] Debuffs = BuffID.Sets.Factory.CreateBoolSet(false, [.. FargowiltasSouls.DebuffIDs]);
    }
}
