using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Collections
{   
    /// <summary>
    /// Crossmod sets that merge with Spirit Reforged's sets.
    /// </summary>
    [ReinitializeDuringResizeArrays]
    public static class SpiritReforgedSets
    {

        /// <summary> Whether this item is considered a sword and should be compatible with the Spirit Reforged sword stand.</summary>
        public static readonly bool[] IsSword = ItemID.Sets.Factory.CreateNamedSet($"SpiritReforged/{nameof(IsSword)}").
            Description("Whether this item is considered a sword").
            RegisterBoolSet();
    }
}
