using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class QueenSlimeEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override float Priority => PriorityID("QueenSlime");

        public override int NPCType => NPCID.QueenSlimeBoss;

        public override bool IsDowned() => NPC.downedQueenSlime;

        public override bool UnlockCondition() => Main.hardMode;
    }
}
