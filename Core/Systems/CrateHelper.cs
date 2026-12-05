using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace FargowiltasSouls.Core.Systems
{
    public static class CrateHelper
    {
        public static void AddDefaultCrateLoot(this ILoot itemLoot, bool hardmode = false)
        {

            IItemDropRule[] oreTypes = [
                ItemDropRule.Common(ItemID.CopperOre, 1, 30, 50),
                ItemDropRule.Common(ItemID.TinOre, 1, 30, 50),
                ItemDropRule.Common(ItemID.IronOre, 1, 30, 50),
                ItemDropRule.Common(ItemID.LeadOre, 1, 30, 50),
                ItemDropRule.Common(ItemID.SilverOre, 1, 30, 50),
                ItemDropRule.Common(ItemID.TungstenOre, 1, 30, 50),
                ItemDropRule.Common(ItemID.GoldOre, 1, 30, 50),
                ItemDropRule.Common(ItemID.PlatinumOre, 1, 30, 50),
            ];
            if (!hardmode)
                itemLoot.Add(new OneFromRulesRule(7, oreTypes));

            // Drop pre-hm bars (except copper/tin)
            IItemDropRule[] oreBars = [
                ItemDropRule.Common(ItemID.IronBar, 1, 10, 21),
                ItemDropRule.Common(ItemID.LeadBar, 1, 10, 21),
                ItemDropRule.Common(ItemID.SilverBar, 1, 10, 21),
                ItemDropRule.Common(ItemID.TungstenBar, 1, 10, 21),
                ItemDropRule.Common(ItemID.GoldBar, 1, 10, 21),
                ItemDropRule.Common(ItemID.PlatinumBar, 1, 10, 21),
            ];
            if (!hardmode)
                itemLoot.Add(new OneFromRulesRule(4, oreBars));

            // Drop an "exploration utility" potion
            IItemDropRule[] explorationPotions = [
                ItemDropRule.Common(ItemID.ObsidianSkinPotion, 1, 2, 5),
                ItemDropRule.Common(ItemID.SpelunkerPotion, 1, 2, 5),
                ItemDropRule.Common(ItemID.HunterPotion, 1, 2, 5),
                ItemDropRule.Common(ItemID.GravitationPotion, 1, 2, 5),
                ItemDropRule.Common(ItemID.MiningPotion, 1, 2, 5),
                ItemDropRule.Common(ItemID.HeartreachPotion, 1, 2, 5),
            ];
            itemLoot.Add(new OneFromRulesRule(4, explorationPotions));

            // Drop (pre-hm) resource potion
            IItemDropRule[] resourcePotions = [
                ItemDropRule.Common(ItemID.HealingPotion, 1, 5, 18),
                ItemDropRule.Common(ItemID.ManaPotion, 1, 5, 18),
            ];
            itemLoot.Add(new OneFromRulesRule(2, resourcePotions));

            // Drop (high-end) bait
            IItemDropRule[] highendBait = [
                ItemDropRule.Common(ItemID.JourneymanBait, 1, 2, 7),
                ItemDropRule.Common(ItemID.MasterBait, 1, 2, 7),
            ];
            itemLoot.Add(new OneFromRulesRule(2, highendBait));
        }

        public static void AddHardmodeCrateLoot(this ILoot itemLoot)
        {
            IItemDropRule[] phmOres = [
                ItemDropRule.Common(ItemID.CopperOre, 1, 30, 50),
                ItemDropRule.Common(ItemID.TinOre, 1, 30, 50),
                ItemDropRule.Common(ItemID.IronOre, 1, 30, 50),
                ItemDropRule.Common(ItemID.LeadOre, 1, 30, 50),
                ItemDropRule.Common(ItemID.SilverOre, 1, 30, 50),
                ItemDropRule.Common(ItemID.TungstenOre, 1, 30, 50),
                ItemDropRule.Common(ItemID.GoldOre, 1, 30, 50),
                ItemDropRule.Common(ItemID.PlatinumOre, 1, 30, 50),
            ];
            IItemDropRule[] phmBars = [
                ItemDropRule.Common(ItemID.IronBar, 1, 10, 21),
                ItemDropRule.Common(ItemID.LeadBar, 1, 10, 21),
                ItemDropRule.Common(ItemID.SilverBar, 1, 10, 21),
                ItemDropRule.Common(ItemID.TungstenBar, 1, 10, 21),
                ItemDropRule.Common(ItemID.GoldBar, 1, 10, 21),
                ItemDropRule.Common(ItemID.PlatinumBar, 1, 10, 21),
            ];
            IItemDropRule[] ores = [
                ItemDropRule.NotScalingWithLuck(ItemID.CobaltOre, 1, 20, 35),
                ItemDropRule.NotScalingWithLuck(ItemID.PalladiumOre, 1, 20, 35),
                ItemDropRule.NotScalingWithLuck(ItemID.MythrilOre, 1, 20, 35),
                ItemDropRule.NotScalingWithLuck(ItemID.OrichalcumOre, 1, 20, 35),
                ItemDropRule.NotScalingWithLuck(ItemID.AdamantiteOre, 1, 20, 35),
                ItemDropRule.NotScalingWithLuck(ItemID.TitaniumOre, 1, 20, 35)
            ];
            SequentialRulesNotScalingWithLuckRule oreRule = new(7, new OneFromRulesRule(5, ores), new OneFromRulesRule(1, phmOres));

            IItemDropRule[] bars = [
                    ItemDropRule.NotScalingWithLuck(ItemID.CobaltBar, 1, 5, 16),
                    ItemDropRule.NotScalingWithLuck(ItemID.PalladiumBar, 1, 5, 16),
                    ItemDropRule.NotScalingWithLuck(ItemID.MythrilBar, 1, 5, 16),
                    ItemDropRule.NotScalingWithLuck(ItemID.OrichalcumBar, 1, 5, 16),
                    ItemDropRule.NotScalingWithLuck(ItemID.AdamantiteBar, 1, 5, 16),
                    ItemDropRule.NotScalingWithLuck(ItemID.TitaniumBar, 1, 5, 16)
            ];
            SequentialRulesNotScalingWithLuckRule barRule = new(4, new OneFromRulesRule(3, 2, bars), new OneFromRulesRule(1, phmBars));
            itemLoot.Add(ItemDropRule.SequentialRulesNotScalingWithLuck(1, oreRule, barRule));
        }
    }
}
