using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    public class KingSlimeEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            
        }

        public override int NPCType => NPCID.KingSlime;
        public override float Priority => PriorityID("KingSlime");

        public override bool IsDowned() => NPC.downedSlimeKing;

        public override bool UnlockCondition() => true;
    }
}
