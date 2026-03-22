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
    internal class DukeFishronEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override float Priority => PriorityID("DukeFishron");
        public override int NPCType => NPCID.DukeFishron;

        public override bool IsDowned() => NPC.downedFishron;
        public override bool UnlockCondition() => NPC.downedGolemBoss;
    }
}
