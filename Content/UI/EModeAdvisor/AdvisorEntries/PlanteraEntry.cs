using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class PlanteraEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override float Priority => PriorityID("Plantera");
        public override int NPCType => NPCID.Plantera;

        public override bool IsDowned() => NPC.downedPlantBoss;
        public override bool UnlockCondition() => NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3;
        public override void SetupCategories()
        {
            AddAccessoriesToCategory("Movement", [[ItemID.BatWings, ItemID.BeeWings, ItemID.ButterflyWings, ItemID.FlameWings, ItemID.Jetpack], [ModContent.ItemType<ChlorophyteEnchant>(), ModContent.ItemType<CrystalAssassinEnchant>(), ModContent.ItemType<MonkEnchant>()], ModContent.ItemType<SupremeDeathbringerFairy>(), ModContent.ItemType<AeolusBoots>()]);
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<WizardEnchant>(), ModContent.ItemType<DubiousCircuitry>(), ModContent.ItemType<PureHeart>(), ModContent.ItemType<AncientHallowEnchant>(), ModContent.ItemType<HallowEnchant>()]);
            AddAccessoriesToCategory("Melee", [ModContent.ItemType<TungstenEnchant>(), ItemID.FireGauntlet]);
            AddAccessoriesToCategory("Ranged", [ModContent.ItemType<AdamantiteEnchant>(), ModContent.ItemType<HuntressEnchant>()]);
            AddAccessoriesToCategory("Magic", [ModContent.ItemType<MythrilEnchant>(), ModContent.ItemType<PearlwoodEnchant>()]);
            AddAccessoriesToCategory("Summon", [ModContent.ItemType<SpiderEnchant>(), ItemID.PygmyNecklace]);
        }
    }
}
