using FargowiltasSouls.Content.Bosses.DeviBoss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class SkeletronEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            
        }

        public override int NPCType => NPCID.SkeletronHead;
        public override float Priority => PriorityID("Skeletron");

        public override bool IsDowned() => NPC.downedBoss3;

        public override bool UnlockCondition() => NPC.downedBoss2;
    }
}
