using FargowiltasSouls.Core.Systems;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class EaterOfWorldsEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            
        }

        public override int NPCType => NPCID.EaterofWorldsHead;
        public override float Priority => PriorityID("EaterOfWorlds");

        public override bool IsDowned() => WorldSavingSystem.DownedEater;

        public override bool UnlockCondition() => NPC.downedBoss1;
    }
}
