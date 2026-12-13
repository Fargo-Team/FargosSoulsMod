using FargowiltasSouls.Content.Bosses.AbomBoss;
using FargowiltasSouls.Core.Systems;
using Terraria;
using Terraria.ModLoader;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Items.Accessories.Souls;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Items.Accessories.Expert;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class AbominationnEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.AbomBoss.BossChecklistIntegration.SpawnInfo";
        }

        public override float Priority => PriorityID("Abominationn");
        public override int NPCType => ModContent.NPCType<AbomBoss>();

        public override bool IsDowned() => WorldSavingSystem.DownedAbom;
        public override bool UnlockCondition() => NPC.downedMoonlord;
        public override void SetupCategories()
        {

            AddAccessoriesToCategory("Movement", [[ModContent.ItemType<FlightMasterySoul>(), ModContent.ItemType<LifeForce>()], [ModContent.ItemType<SupersonicSoul>(), ModContent.ItemType<DeathForce>()]]);
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<UniverseCore>(), ModContent.ItemType<CosmoForce>(), ModContent.ItemType<TerraForce>(), ModContent.ItemType<NatureForce>(), ModContent.ItemType<SpiritForce>(), ModContent.ItemType<WillForce>()]);
            AddAccessoriesToCategory("Melee", [ModContent.ItemType<BerserkerSoul>()]);
            AddAccessoriesToCategory("Ranged", [ModContent.ItemType<SnipersSoul>()]);
            AddAccessoriesToCategory("Magic", [ModContent.ItemType<ArchWizardsSoul>()]);
            AddAccessoriesToCategory("Summon", [ModContent.ItemType<ConjuristsSoul>()]);
        }
    }
}
