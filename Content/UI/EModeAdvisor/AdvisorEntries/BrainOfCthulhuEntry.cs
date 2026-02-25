using FargowiltasSouls.Core.Systems;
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
    internal class BrainOfCthulhuEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            
        }

        public override int NPCType => NPCID.BrainofCthulhu;
        public override float Priority => PriorityID("BrainOfCthulhu");

        public override bool IsDowned() => WorldSavingSystem.DownedBrain;

        public override bool UnlockCondition() => NPC.downedBoss1;
    }
}
