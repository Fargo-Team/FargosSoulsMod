using FargowiltasSouls.Content.Bosses.Champions.Cosmos;
using FargowiltasSouls.Core.Systems;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal class EridanusEntry : AdvisorEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.CosmosChampion.BossChecklistIntegration.SpawnInfo";
        }

        public override float Priority => PriorityID("Eridanus");
        public override int NPCType => ModContent.NPCType<CosmosChampion>();

        public override bool IsDowned() => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.CosmosChampion];
        public override bool UnlockCondition() => NPC.downedMoonlord;
    }
}
