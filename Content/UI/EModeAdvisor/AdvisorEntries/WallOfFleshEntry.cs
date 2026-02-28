using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class WallOfFleshEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            
        }

        public override int NPCType => NPCID.WallofFlesh;
        public override float Priority => PriorityID("WallOfFlesh");

        public override bool IsDowned() => Main.hardMode;

        public override bool UnlockCondition() => NPC.downedBoss3;
    }
}
