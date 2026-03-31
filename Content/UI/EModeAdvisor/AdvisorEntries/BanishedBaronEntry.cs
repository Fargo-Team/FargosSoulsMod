using FargowiltasSouls.Content.Bosses.BanishedBaron;
using FargowiltasSouls.Core.Systems;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class BanishedBaronEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.BanishedBaron.BossChecklistIntegration.SpawnInfo";
        }

        public override float Priority => PriorityID("BanishedBaron");

        public override int NPCType => ModContent.NPCType<BanishedBaron>();

        public override bool IsDowned() => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.BanishedBaron];

        public override bool UnlockCondition() => Main.hardMode;
    }
}
