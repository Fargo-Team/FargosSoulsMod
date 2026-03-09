using FargowiltasSouls.Core.Systems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class EmpressOfLightEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override float Priority => PriorityID("EmpressOfLight");
        public override int NPCType => NPCID.HallowBoss;

        public override bool IsDowned() => NPC.downedEmpressOfLight;
        public override bool UnlockCondition() => NPC.downedGolemBoss;
    }
}
