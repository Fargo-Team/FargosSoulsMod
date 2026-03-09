using ReLogic.Reflection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Collections
{
    internal class SoulsBuffSets
    {
        public static SetFactory BuffFactory = new SetFactory(BuffLoader.BuffCount, "FargowiltasSouls/BuffID", Search);
        public static IdDictionary Search = IdDictionary.Create<BuffID, int>();
        public static bool[] Debuffs = BuffFactory.CreateBoolSet(false, [.. FargowiltasSouls.DebuffIDs]);
    }
}
