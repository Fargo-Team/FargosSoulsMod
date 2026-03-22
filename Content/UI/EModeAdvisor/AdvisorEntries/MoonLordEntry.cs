using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class MoonLordEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override float Priority => PriorityID("MoonLord");
        public override int NPCType => NPCID.MoonLordCore;

        public override bool IsDowned() => NPC.downedMoonlord;
        public override bool UnlockCondition() => NPC.downedAncientCultist;
    }
}
