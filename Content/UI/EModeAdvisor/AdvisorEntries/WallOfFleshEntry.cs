using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Items.Consumables;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class WallOfFleshEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {

        }

        public override int NPCType => NPCID.WallofFlesh;
        public override float Priority => PriorityID("WallOfFlesh");

        public override bool IsDowned() => Main.hardMode;

        public override bool UnlockCondition() => NPC.downedBoss3;
        public override void SetupCategories()
        {
            AddAccessoriesToCategory("Movement", [ModContent.ItemType<ZephyrBoots>(), ModContent.ItemType<SupremeDeathbringerFairy>()]);
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<BionomicCluster>(), ModContent.ItemType<SparklingAdoration>(), ModContent.ItemType<MoltenEnchant>(), ModContent.ItemType<ObsidianEnchant>()]);
            AddAccessoriesToCategory("Melee", [ModContent.ItemType<TungstenEnchant>()]);
            AddAccessoriesToCategory("Magic", [ItemID.ManaRegenerationBand]);
            AddAccessoriesToCategory("Summon", [ItemID.PygmyNecklace]);
        }
    }
}
