using FargowiltasSouls.Content.Bosses.DeviBoss;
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
    internal class EaterOfWorldsEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            
        }

        public override int NPCType => NPCID.EaterofWorldsHead;
        public override float Priority => PriorityID("EaterOfWorlds");

        public override bool IsDowned() => WorldSavingSystem.DownedEater;

        public override bool UnlockCondition() => NPC.downedBoss1;
    }
}
