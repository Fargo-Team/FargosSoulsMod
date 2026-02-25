using FargowiltasSouls.Content.Bosses.CursedCoffin;
using FargowiltasSouls.Core.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    public class CursedCoffinEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.CursedCoffin.BossChecklistIntegration.SpawnInfo";
        }

        public override int NPCType => ModContent.NPCType<CursedCoffin>();
        public override float Priority => PriorityID("CursedCoffin");

        public override bool IsDowned() => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.CursedCoffin];

        public override bool UnlockCondition() => NPC.downedBoss1;
    }
}
