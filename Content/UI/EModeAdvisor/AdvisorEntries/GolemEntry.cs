using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class GolemEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override float Priority => PriorityID("Golem");
        public override int NPCType => NPCID.Golem;

        public override bool IsDowned() => NPC.downedGolemBoss;
        public override bool UnlockCondition() => NPC.downedPlantBoss;
    }
}
