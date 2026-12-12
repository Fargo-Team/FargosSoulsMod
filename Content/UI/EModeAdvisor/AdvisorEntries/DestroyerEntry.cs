using Terraria;
using Terraria.ID;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class DestroyerEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override float Priority => PriorityID("Destroyer");
        public override int NPCType => NPCID.TheDestroyer;

        public override bool IsDowned() => NPC.downedMechBoss1;
        public override bool UnlockCondition() => Main.hardMode;
        public override void SetupCategories()
        {
            AddAccessoriesToCategory("Movement", [[ItemID.HarpyWings, ItemID.FrozenWings, ItemID.FairyWings, ItemID.DemonWings, ModContent.ItemType<GelicWings>()], [ModContent.ItemType<CrystalAssassinEnchant>(), ItemID.EoCShield], ModContent.ItemType<SupremeDeathbringerFairy>(), ModContent.ItemType<CobaltEnchant>()]);
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<WizardEnchant>(), ModContent.ItemType<CopperEnchant>(), ModContent.ItemType<ForbiddenEnchant>(), ModContent.ItemType<TitaniumEnchant>()]);
            AddAccessoriesToCategory("Melee", [ModContent.ItemType<TungstenEnchant>(), ModContent.ItemType<MoltenEnchant>()]);
            AddAccessoriesToCategory("Ranged", [ModContent.ItemType<AdamantiteEnchant>()]);
            AddAccessoriesToCategory("Magic", [ModContent.ItemType<MythrilEnchant>(), ModContent.ItemType<PearlwoodEnchant>()]);
            AddAccessoriesToCategory("Summon", [ModContent.ItemType<SpiderEnchant>(), ItemID.PygmyNecklace]);
        }
    }
}
