using FargowiltasSouls.Content.Bosses.AbomBoss;
using FargowiltasSouls.Content.Bosses.MutantBoss;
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
    internal class MutantEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.MutantBoss.BossChecklistIntegration.SpawnInfo";
        }

        public override float Priority => PriorityID("Mutant");
        public override int NPCType => ModContent.NPCType<MutantBoss>();

        public override bool IsDowned() => WorldSavingSystem.DownedMutant;
        public override bool UnlockCondition() => WorldSavingSystem.DownedAbom;
    }
}
