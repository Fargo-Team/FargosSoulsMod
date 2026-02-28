using FargowiltasSouls.Content.Bosses.Lifelight;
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
    internal class PlanteraEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override float Priority => PriorityID("Plantera");
        public override int NPCType => NPCID.Plantera;

        public override bool IsDowned() => NPC.downedPlantBoss;
        public override bool UnlockCondition() => NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3;
    }
}
