using FargowiltasSouls.Content.Bosses.Champions.Earth;
using FargowiltasSouls.Content.Bosses.Champions.Life;
using FargowiltasSouls.Content.Bosses.Champions.Nature;
using FargowiltasSouls.Content.Bosses.Champions.Shadow;
using FargowiltasSouls.Content.Bosses.Champions.Spirit;
using FargowiltasSouls.Content.Bosses.Champions.Terra;
using FargowiltasSouls.Content.Bosses.Champions.Timber;
using FargowiltasSouls.Content.Bosses.Champions.Will;
using FargowiltasSouls.Core.Systems;
using Terraria;
using Terraria.ModLoader;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    internal abstract class ChampionEntry : AdvisorEntry
    {
        public override bool UnlockCondition() => NPC.downedMoonlord;
        public override float Priority => PriorityID("Eridanus") - 0.01f;
    }

    internal class TimberChampionEntry : ChampionEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.TimberChampion.BossChecklistIntegration.SpawnInfo";
        }

        public override int NPCType => ModContent.NPCType<TimberChampion>();
        public override bool IsDowned() => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.TimberChampion];
    }

    internal class TerraChampionEntry : ChampionEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.TerraChampion.BossChecklistIntegration.SpawnInfo";
        }

        public override int NPCType => ModContent.NPCType<TerraChampion>();
        public override bool IsDowned() => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.TerraChampion];
    }

    internal class EarthChampionEntry : ChampionEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.EarthChampion.BossChecklistIntegration.SpawnInfo";
        }

        public override int NPCType => ModContent.NPCType<EarthChampion>();
        public override bool IsDowned() => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.EarthChampion];
    }

    internal class ShadowChampionEntry : ChampionEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.ShadowChampion.BossChecklistIntegration.SpawnInfo";
        }

        public override int NPCType => ModContent.NPCType<ShadowChampion>();
        public override bool IsDowned() => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.ShadowChampion];
    }

    internal class SpiritChampionEntry : ChampionEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.SpiritChampion.BossChecklistIntegration.SpawnInfo";
        }

        public override int NPCType => ModContent.NPCType<SpiritChampion>();
        public override bool IsDowned() => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.SpiritChampion];
    }

    internal class LifeChampionEntry : ChampionEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.LifeChampion.BossChecklistIntegration.SpawnInfo";
        }

        public override int NPCType => ModContent.NPCType<LifeChampion>();
        public override bool IsDowned() => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.LifeChampion];
    }

    internal class NatureChampionEntry : ChampionEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.NatureChampion.BossChecklistIntegration.SpawnInfo";
        }

        public override int NPCType => ModContent.NPCType<NatureChampion>();
        public override bool IsDowned() => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.NatureChampion];
    }

    internal class WillChampionEntry : ChampionEntry
    {
        public override void SetStaticDefaults()
        {
            OverrideSummonMethodText = "Mods.FargowiltasSouls.NPCs.WillChampion.BossChecklistIntegration.SpawnInfo";
        }

        public override int NPCType => ModContent.NPCType<WillChampion>();
        public override bool IsDowned() => WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.WillChampion];
    }
}
