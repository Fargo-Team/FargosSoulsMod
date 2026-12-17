using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Core.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class BetsyEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override float Priority => PriorityID("Betsy");
        public override int NPCType => NPCID.DD2Betsy;

        public override bool IsDowned() => WorldSavingSystem.DownedBetsy;
        public override bool UnlockCondition() => NPC.downedGolemBoss;
        public override int HeadVariant => 1;
        public override void SetupCategories()
        {

            AddAccessoriesToCategory("Movement", [[ItemID.GhostWings, ItemID.SpookyWings, ItemID.FestiveWings, ItemID.Hoverboard, ItemID.BeetleWings], [ModContent.ItemType<ChlorophyteEnchant>(), ModContent.ItemType<CrystalAssassinEnchant>(), ModContent.ItemType<MonkEnchant>(), ItemID.MasterNinjaGear], ModContent.ItemType<AeolusBoots>()]);
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<BeetleEnchant>(), ModContent.ItemType<LithosphericLantern>(), ModContent.ItemType<LihzahrdTreasureBox>(), ModContent.ItemType<SpectreEnchant>(), ModContent.ItemType<SpookyEnchant>()]);
            AddAccessoriesToCategory("Melee", [ModContent.ItemType<TungstenEnchant>(), ItemID.FireGauntlet]);
            AddAccessoriesToCategory("Ranged", [ModContent.ItemType<AdamantiteEnchant>(), ItemID.ReconScope]);
            AddAccessoriesToCategory("Magic", [ModContent.ItemType<MythrilEnchant>(), ModContent.ItemType<PearlwoodEnchant>()]);
            AddAccessoriesToCategory("Summon", [ItemID.PapyrusScarab]);
        }
    }
}
