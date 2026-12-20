using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class MoonLordEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override float Priority => PriorityID("MoonLord");
        public override int NPCType => NPCID.MoonLordCore;

        public override bool IsDowned() => NPC.downedMoonlord;
        public override bool UnlockCondition() => NPC.downedAncientCultist;
        public override void SetupCategories()
        {

            AddAccessoriesToCategory("Movement", [[ItemID.FishronWings, ItemID.BetsyWings, ItemID.RainbowWings, ModContent.ItemType<ValhallaKnightEnchant>()], [ModContent.ItemType<ShinobiEnchant>(), ItemID.MasterNinjaGear], ItemID.EmpressFlightBooster]);
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<VerdantDoomsayerMask>(), ModContent.ItemType<MutantAntibodies>(), ModContent.ItemType<PrecisionSeal>(),ModContent.ItemType<PumpkingsCape>(), [ModContent.ItemType<BeetleEnchant>(),  ModContent.ItemType<SpectreEnchant>()]]);
        }
    }
}
