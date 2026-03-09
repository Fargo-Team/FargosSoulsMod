using FargowiltasSouls.Content.Bosses.DeviBoss;
using FargowiltasSouls.Content.Items.Summons;
using FargowiltasSouls.Core.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class DevianttEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.DeviBoss.BossChecklistIntegration.SpawnInfo";
        }

        public override int NPCType => ModContent.NPCType<DeviBoss>();
        public override float Priority => PriorityID("Deviantt");

        public override bool IsDowned() => WorldSavingSystem.DownedDevi;

        public override bool UnlockCondition() => NPC.downedBoss3;
    }
}
