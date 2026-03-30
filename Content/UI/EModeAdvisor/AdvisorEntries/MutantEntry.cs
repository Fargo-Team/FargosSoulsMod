using FargowiltasSouls.Content.Bosses.MutantBoss;
using FargowiltasSouls.Core.Systems;
using Terraria.ModLoader;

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

        public override bool IsDowned() => WorldSavingSystem.DownedMutant;
        public override bool UnlockCondition() => WorldSavingSystem.DownedAbom;
    }
}
