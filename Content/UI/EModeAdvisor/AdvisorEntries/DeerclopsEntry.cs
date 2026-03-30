using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class DeerclopsEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            
        }

        public override int NPCType => NPCID.Deerclops;
        public override float Priority => PriorityID("Deerclops");

        public override bool IsDowned() => NPC.downedDeerclops;

        public override bool UnlockCondition() => NPC.downedBoss2;
    }
}
