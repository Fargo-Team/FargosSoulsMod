using FargowiltasSouls.Content.Bosses.Champions.Cosmos;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Items.Accessories.Souls;
using FargowiltasSouls.Core.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class EridanusEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.CosmosChampion.BossChecklistIntegration.SpawnInfo";
        }

        public override float Priority => PriorityID("Eridanus");
        public override int NPCType => ModContent.NPCType<CosmosChampion>();

        public override bool IsDowned() => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.CosmosChampion];
        public override bool UnlockCondition() => NPC.downedMoonlord;
        public override void SetupCategories()
        {

            AddAccessoriesToCategory("Movement", [[ModContent.ItemType<FlightMasterySoul>(), ModContent.ItemType<LifeForce>()], [ModContent.ItemType<SupersonicSoul>(), ModContent.ItemType<DeathForce>()]]);
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<ColossusSoul>(), ModContent.ItemType<TimberForce>(), ModContent.ItemType<EarthForce>(), ModContent.ItemType<TerraForce>(), ModContent.ItemType<SpiritForce>(), ModContent.ItemType<WillForce>()]);
            AddAccessoriesToCategory("Melee", [ModContent.ItemType<BerserkerSoul>(), ModContent.ItemType<SolarEnchant>()]);
            AddAccessoriesToCategory("Ranged", [ModContent.ItemType<SnipersSoul>(), ModContent.ItemType<VortexEnchant>()]);
            AddAccessoriesToCategory("Magic", [ModContent.ItemType<ArchWizardsSoul>(), ModContent.ItemType<NebulaEnchant>()]);
            AddAccessoriesToCategory("Summon", [ModContent.ItemType<ConjuristsSoul>(), ModContent.ItemType<StardustEnchant>()]);
        }
    }
}
