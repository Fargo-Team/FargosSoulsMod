using FargowiltasSouls.Content.Items.Summons;
using FargowiltasSouls.Core.ItemDropRules.Conditions;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

namespace FargowiltasSouls.Core.Globals
{
    public class WeatherMinibossSummonDrop : GlobalNPC
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;

        public override void ModifyGlobalLoot(GlobalLoot globalLoot)
        {
            globalLoot.Add(ItemDropRule.ByCondition(new PortableAntColonyDropCondition(), ModContent.ItemType<PortableAntColony>(), 40));
            globalLoot.Add(ItemDropRule.ByCondition(new SlimyBranchDropCondition(), ModContent.ItemType<SlimyBranch>(), 40));
            globalLoot.Add(ItemDropRule.ByCondition(new SnatcherSeedDropCondition(), ModContent.ItemType<DragonSeed>(), 200));
        }
    }
}