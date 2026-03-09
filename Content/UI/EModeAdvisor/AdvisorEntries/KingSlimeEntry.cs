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
    public class KingSlimeEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            
        }

        public override int NPCType => NPCID.KingSlime;
        public override float Priority => PriorityID("KingSlime");

        public override bool IsDowned() => NPC.downedSlimeKing;

        public override bool UnlockCondition() => true;
    }
}
