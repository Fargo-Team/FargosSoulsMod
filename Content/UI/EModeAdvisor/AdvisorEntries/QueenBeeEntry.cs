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
    internal class QueenBeeEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            
        }

        public override int NPCType => NPCID.QueenBee;
        public override float Priority => PriorityID("QueenBee");

        public override bool IsDowned() => NPC.downedQueenBee;

        public override bool UnlockCondition() => NPC.downedBoss2;
    }
}
