using FargowiltasSouls.Core;
using Terraria;
using Terraria.GameContent.Achievements;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Achievements.Boss
{
    public class FirstEternityBossAchievement : ModAchievement
    {
        public override string TextureName => FargoTexture.Content.Achievements.BossAchievements.KEY;

        public override int Index => 1;

        public CustomFlagCondition Condition { get; private set; }

        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(Terraria.Achievements.AchievementCategory.Slayer);

            Condition = AddCondition("EternityModeCheck");

            AchievementsHelper.OnNPCKilled += NPCKilledListener;
        }

        public override void Unload()
        {
            AchievementsHelper.OnNPCKilled -= NPCKilledListener;
        }

        private void NPCKilledListener(Player player, short npcId)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            if (!ModeHandler.EternityMode)
                return;
            if (!ContentSamples.NpcsByNetId.TryGetValue(npcId, out NPC sample) || !sample.boss)
                return;
            if (sample.ModNPC != null && sample.ModNPC.Mod != Mod)
                return;

            Condition.Complete();
        }

        public override Position GetDefaultPosition() => new After("EYE_ON_YOU");
    }
}