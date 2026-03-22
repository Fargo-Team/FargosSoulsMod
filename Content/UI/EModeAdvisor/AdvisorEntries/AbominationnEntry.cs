using FargowiltasSouls.Content.Bosses.AbomBoss;
using FargowiltasSouls.Content.Bosses.Champions.Cosmos;
using FargowiltasSouls.Core.Systems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class AbominationnEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.AbomBoss.BossChecklistIntegration.SpawnInfo";
        }

        public override float Priority => PriorityID("Abominationn");
        public override int NPCType => ModContent.NPCType<AbomBoss>();

        public override bool IsDowned() => WorldSavingSystem.DownedAbom;
        public override bool UnlockCondition() => NPC.downedMoonlord;
    }
}
