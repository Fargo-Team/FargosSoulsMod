using FargowiltasSouls.Content.Bosses.Lifelight;
using FargowiltasSouls.Content.Items.Placables.Furniture;
using FargowiltasSouls.Content.Items.Placables.Furniture.Monoliths;
using FargowiltasSouls.Content.Items.Vanity.Masks;
using FargowiltasSouls.Content.Items.Weapons.Lifelight;
using System.Data;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.BossBags
{
    public class LifelightBag : BossBag
    {
        protected override bool IsPreHMBag => false;

        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<LifelightMask>(), 7));
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<BeaconofLight>(), 7));
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<LifeRevitalizer>()));
            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<Lifelight>()));
            itemLoot.Add(ItemDropRule.FewFromOptions(2, 1,
            [
                ModContent.ItemType<EnchantedLifeblade>(),
                ModContent.ItemType<Lightslinger>(),
                ModContent.ItemType<CrystallineCongregation>(),
                ModContent.ItemType<KamikazePixieStaff>()
            ]));
            itemLoot.Add(ItemDropRule.Common(ItemID.SoulofLight, 1, 3, 3));
            itemLoot.Add(ItemDropRule.Common(ItemID.PixieDust, 1, 25, 25));
        }
    }
}