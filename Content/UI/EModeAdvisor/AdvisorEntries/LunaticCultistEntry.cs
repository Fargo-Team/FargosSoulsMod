using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class LunaticCultistEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override float Priority => PriorityID("LunaticCultist");
        public override int NPCType => NPCID.CultistBoss;

        public override bool IsDowned() => NPC.downedAncientCultist;
        public override bool UnlockCondition() => NPC.downedGolemBoss;
        public override void SetupCategories()
        {

            AddAccessoriesToCategory("Movement", [[ItemID.FishronWings, ItemID.BetsyWings, ItemID.RainbowWings, ModContent.ItemType<ValhallaKnightEnchant>()], [ModContent.ItemType<ShinobiEnchant>(), ItemID.MasterNinjaGear], ItemID.EmpressFlightBooster]);
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<PrecisionSeal>(), ModContent.ItemType<MutantAntibodies>(), ItemID.CelestialShell, ModContent.ItemType<SpectreEnchant>()]);
            AddAccessoriesToCategory("Melee", [ModContent.ItemType<TungstenEnchant>(), ItemID.FireGauntlet]);
            AddAccessoriesToCategory("Ranged", [ModContent.ItemType<RedRidingEnchant>(), ItemID.ReconScope]);
            AddAccessoriesToCategory("Magic", [ModContent.ItemType<MythrilEnchant>(), ModContent.ItemType<PearlwoodEnchant>()]);
            AddAccessoriesToCategory("Summon", [ItemID.PapyrusScarab]);
        }
    }
}
