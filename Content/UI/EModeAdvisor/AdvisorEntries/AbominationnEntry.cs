using FargowiltasSouls.Content.Bosses.AbomBoss;
using FargowiltasSouls.Core.Systems;
using Terraria;
using Terraria.ModLoader;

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
    }
}
