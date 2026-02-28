using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class LunaticCultistEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override float Priority => PriorityID("LunaticCultist");
        public override int NPCType => NPCID.CultistBoss;

        public override bool IsDowned() => NPC.downedAncientCultist;
        public override bool UnlockCondition() => NPC.downedGolemBoss;
    }
}
