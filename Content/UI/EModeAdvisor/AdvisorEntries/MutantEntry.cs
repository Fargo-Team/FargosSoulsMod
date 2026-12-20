using FargowiltasSouls.Content.Bosses.MutantBoss;
using FargowiltasSouls.Core.Systems;
using Terraria.ModLoader;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Items.Accessories.Souls;
using FargowiltasSouls.Content.Items.Accessories.Expert;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class MutantEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.MutantBoss.BossChecklistIntegration.SpawnInfo";
        }

        public override float Priority => PriorityID("Mutant");
        public override int NPCType => ModContent.NPCType<MutantBoss>();
        public override int HeadVariant => 2;
        public override bool CombatOnly => true;
        public override bool IsDowned() => WorldSavingSystem.DownedMutant;
        public override bool UnlockCondition() => WorldSavingSystem.DownedAbom;
        public override void SetupCategories()
        {
            AddAccessoriesToCategory("Combat", [ModContent.ItemType<DimensionSoul>(), ModContent.ItemType<UniverseSoul>(), ModContent.ItemType<TerrariaSoul>(), ModContent.ItemType<MasochistSoul>(), ModContent.ItemType<UniverseCore>(), ModContent.ItemType<BurningDesire>(), ModContent.ItemType<AnabasisCell>()]);
        }
    }
}
