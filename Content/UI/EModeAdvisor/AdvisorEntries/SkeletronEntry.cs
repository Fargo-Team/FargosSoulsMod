using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class SkeletronEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            
        }

        public override int NPCType => NPCID.SkeletronHead;
        public override float Priority => PriorityID("Skeletron");

        public override bool IsDowned() => NPC.downedBoss3;

        public override bool UnlockCondition() => NPC.downedBoss2;
    }
}
