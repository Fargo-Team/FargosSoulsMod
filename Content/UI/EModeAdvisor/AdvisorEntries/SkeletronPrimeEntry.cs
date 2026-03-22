using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class SkeletronPrimeEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override float Priority => PriorityID("SkeletronPrime");
        public override int NPCType => NPCID.SkeletronPrime;

        public override bool IsDowned() => NPC.downedMechBoss3;
        public override bool UnlockCondition() => Main.hardMode;
    }
}
