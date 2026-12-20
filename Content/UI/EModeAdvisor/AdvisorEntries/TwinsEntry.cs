using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class TwinsEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            AltNPCTypes = [NPCID.Retinazer];
        }

        public override float Priority => PriorityID("Twins");
        public override int NPCType => NPCID.Spazmatism;

        public override bool IsDowned() => NPC.downedMechBoss2;
        public override bool UnlockCondition() => Main.hardMode;
        public override void SetupCategories()
        {
            AddAccessoriesToCategory("Movement", [[ItemID.HarpyWings, ItemID.FrozenWings, ItemID.FairyWings, ItemID.DemonWings, ModContent.ItemType<GelicWings>()], [ModContent.ItemType<CrystalAssassinEnchant>(), ItemID.EoCShield], ModContent.ItemType<SupremeDeathbringerFairy>(), ModContent.ItemType<CobaltEnchant>()]);
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<WizardEnchant>(), ModContent.ItemType<PalladiumEnchant>(), ModContent.ItemType<ObsidianEnchant>(), ModContent.ItemType<OrichalcumEnchant>()]);
            AddAccessoriesToCategory("Melee", [ModContent.ItemType<TungstenEnchant>(), ModContent.ItemType<MoltenEnchant>()]);
            AddAccessoriesToCategory("Ranged", [ModContent.ItemType<AdamantiteEnchant>()]);
            AddAccessoriesToCategory("Magic", [ModContent.ItemType<MythrilEnchant>(), ModContent.ItemType<PearlwoodEnchant>()]);
            AddAccessoriesToCategory("Summon", [ModContent.ItemType<SpiderEnchant>(), ItemID.PygmyNecklace]);
        }
    }
}
