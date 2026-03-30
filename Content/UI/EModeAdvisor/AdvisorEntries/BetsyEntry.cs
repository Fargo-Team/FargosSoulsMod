using FargowiltasSouls.Core.Systems;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class BetsyEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override float Priority => PriorityID("Betsy");
        public override int NPCType => NPCID.DD2Betsy;

        public override bool IsDowned() => WorldSavingSystem.DownedBetsy;
        public override bool UnlockCondition() => NPC.downedGolemBoss;
    }
}
