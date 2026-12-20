using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class GolemEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override float Priority => PriorityID("Golem");
        public override int NPCType => NPCID.Golem;

        public override bool IsDowned() => NPC.downedGolemBoss;
        public override bool UnlockCondition() => NPC.downedPlantBoss;
        public override void SetupCategories()
        {
            
            AddAccessoriesToCategory("Movement", [[ItemID.GhostWings, ItemID.SpookyWings, ItemID.FestiveWings, ItemID.Hoverboard], [ModContent.ItemType<ChlorophyteEnchant>(), ModContent.ItemType<CrystalAssassinEnchant>(), ModContent.ItemType<MonkEnchant>(), ItemID.MasterNinjaGear],  ModContent.ItemType<AeolusBoots>()]);
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<WizardEnchant>(), ModContent.ItemType<LithosphericLantern>(), ModContent.ItemType<SpectreEnchant>(), ModContent.ItemType<DubiousCircuitry>(), ItemID.FrozenShield]);
            AddAccessoriesToCategory("Melee", [ModContent.ItemType<TungstenEnchant>(), ItemID.FireGauntlet]);
            AddAccessoriesToCategory("Ranged", [ModContent.ItemType<AdamantiteEnchant>(), ModContent.ItemType<HuntressEnchant>()]);
            AddAccessoriesToCategory("Magic", [ModContent.ItemType<MythrilEnchant>(), ModContent.ItemType<PearlwoodEnchant>()]);
            AddAccessoriesToCategory("Summon", [ItemID.PapyrusScarab]);
        }
    }
}
