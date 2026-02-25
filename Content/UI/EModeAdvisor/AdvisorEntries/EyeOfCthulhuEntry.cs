using FargowiltasSouls.Content.Bosses.DeviBoss;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    public class EyeOfCthulhuEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            
        }

        public override int NPCType => NPCID.EyeofCthulhu;
        public override float Priority => PriorityID("EyeOfCthulhu");

        public override bool IsDowned() => NPC.downedBoss1;

        public override bool UnlockCondition() => true;
    }
}
