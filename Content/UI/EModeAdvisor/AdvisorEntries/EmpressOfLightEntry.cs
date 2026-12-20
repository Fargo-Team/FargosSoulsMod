using FargowiltasSouls.Content.Items.Accessories;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class EmpressOfLightEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override float Priority => PriorityID("EmpressOfLight");
        public override int NPCType => NPCID.HallowBoss;

        public override bool IsDowned() => NPC.downedEmpressOfLight;
        public override bool UnlockCondition() => NPC.downedGolemBoss;
        public override void SetupCategories()
        {

            AddAccessoriesToCategory("Movement", [[ItemID.GhostWings, ItemID.SpookyWings, ItemID.FestiveWings, ItemID.Hoverboard, ItemID.BeetleWings], [ModContent.ItemType<CrystalAssassinEnchant>(), ItemID.MasterNinjaGear], ModContent.ItemType<AeolusBoots>()]);
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<IceQueensTiara>(), ModContent.ItemType<SpectreEnchant>(), ItemID.CelestialShell, ModContent.ItemType<Devilshield>()]);
            AddAccessoriesToCategory("Melee", [ModContent.ItemType<TungstenEnchant>(), ItemID.FireGauntlet]);
            AddAccessoriesToCategory("Ranged", [ModContent.ItemType<AdamantiteEnchant>(), ItemID.ReconScope]);
            AddAccessoriesToCategory("Magic", [ModContent.ItemType<MythrilEnchant>(), ModContent.ItemType<PearlwoodEnchant>()]);
            AddAccessoriesToCategory("Summon", [ItemID.PapyrusScarab]);
        }
    }
}
