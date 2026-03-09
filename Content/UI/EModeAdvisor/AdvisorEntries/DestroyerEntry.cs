using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class DestroyerEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override float Priority => PriorityID("Destroyer");
        public override int NPCType => NPCID.TheDestroyer;

        public override bool IsDowned() => NPC.downedMechBoss1;
        public override bool UnlockCondition() => Main.hardMode;
    }
}
