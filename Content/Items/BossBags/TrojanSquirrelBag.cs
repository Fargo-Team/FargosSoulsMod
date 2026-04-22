using Fargowiltas.Content.Items.Weapons;
using FargowiltasSouls.Content.Bosses.TrojanSquirrel;
using FargowiltasSouls.Content.Items.Accessories;
using FargowiltasSouls.Content.Items.Accessories.Expert;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Items.Vanity.Masks;
using FargowiltasSouls.Content.Items.Weapons.Challengers;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.BossBags
{
    public class TrojanSquirrelBag : BossBag
    {
        protected override bool IsPreHMBag => true;

        public override void ModifyItemLoot(ItemLoot itemLoot)
        {   
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<TrojanMask>(), 7));

            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<LivingWoodPlanks>(), 1, 50, 50));

            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<BoxofGizmos>()));
            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<TrojanSquirrel>()));
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<LumberJaxe>(), 5));
            itemLoot.Add(ItemDropRule.Common(ItemID.SquirrelHook));
            itemLoot.Add(ItemDropRule.Common(ItemID.Acorn, 1, 15, 25));
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<SquirrelCharm>()));
            itemLoot.Add(ItemDropRule.OneFromOptions(1,
            [
                ItemID.Squirrel,
                ItemID.SquirrelRed
            ]));
            itemLoot.Add(ItemDropRule.OneFromOptions(1,
            [
                ModContent.ItemType<TreeChainsaw>(),
                ModContent.ItemType<AcornCannon>(),
                ModContent.ItemType<SnowballStaff>(),
                ModContent.ItemType<KamikazeSquirrelStaff>()
            ]));
        }
    }
}