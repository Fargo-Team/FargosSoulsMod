using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class TwinsEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            AltNPCTypes = [NPCID.Retinazer];
        }

        public override float Priority => PriorityID("Twins");
        public override int NPCType => NPCID.Spazmatism;

        public override bool IsDowned() => NPC.downedMechBoss2;
        public override bool UnlockCondition() => Main.hardMode;
    }
}
