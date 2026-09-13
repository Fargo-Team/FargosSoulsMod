using FargowiltasSouls.Content.Bosses.BanishedBaron;
using FargowiltasSouls.Content.Items.Accessories.Expert;
using FargowiltasSouls.Content.Items.Vanity.Masks;
using FargowiltasSouls.Content.Items.Weapons.Challengers;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.BossBags
{
    public class BanishedBaronBag : BossBag
    {
        protected override bool IsPreHMBag => true; //so it doesn't drop dev sets
        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<RustedOxygenTankInactive>()));
            itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<BanishedBaron>()));

            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<BaronMask>(), 7));
            itemLoot.Add(ItemDropRule.FewFromOptions(2, 1, ModContent.ItemType<TheBaronsTusk>(), ModContent.ItemType<RoseTintedVisor>(), ModContent.ItemType<NavalRustrifle>(), ModContent.ItemType<DecrepitAirstrikeRemote>()));
            itemLoot.Add(ItemDropRule.OneFromOptions(1,
                ItemID.AnglerHat,
                ItemID.AnglerVest,
                ItemID.AnglerPants,
                ItemID.HighTestFishingLine,
                ItemID.AnglerEarring,
                ItemID.TackleBox,
                ItemID.Sextant,
                ItemID.WeatherRadio,
                ItemID.FishermansGuide,
                ItemID.FishingBobber));
            itemLoot.Add(ItemDropRule.Common(ItemID.GoldenBugNet, 50, 1, 1));
            itemLoot.Add(ItemDropRule.Common(ItemID.GoldenFishingRod, 150, 1, 1));
        }
    }
}