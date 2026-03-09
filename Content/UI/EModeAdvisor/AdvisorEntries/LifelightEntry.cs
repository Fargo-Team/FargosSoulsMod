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
    internal class LifelightEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.Lifelight.BossChecklistIntegration.SpawnInfo";
        }

        public override float Priority => PriorityID("Lifelight");
        public override int NPCType => ModContent.NPCType<Lifelight>();

        public override bool IsDowned() => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.Lifelight];
        public override bool UnlockCondition() => NPC.downedMechBossAny;
    }
}
