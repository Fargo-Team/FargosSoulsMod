using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class QueenBeeEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            
        }

        public override int NPCType => NPCID.QueenBee;
        public override float Priority => PriorityID("QueenBee");

        public override bool IsDowned() => NPC.downedQueenBee;

        public override bool UnlockCondition() => NPC.downedBoss2;
    }
}
