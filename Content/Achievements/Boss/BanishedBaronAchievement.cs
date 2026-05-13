using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Bosses.BanishedBaron;
using Terraria.Achievements;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Achievements.Boss
{
    public class BanishedBaronAchievement : ModAchievement
    {
        public override string TextureName => FargoAssets.GetAssetString("Content/Achievements", "BossAchievements");

        public override int Index => 6;

        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(Terraria.Achievements.AchievementCategory.Slayer);

            AddNPCKilledCondition("BanishedBaronKillCondition", ModContent.NPCType<BanishedBaron>());
        }

        public override Position GetDefaultPosition() => new After("HEAD_IN_THE_CLOUDS");
        public override Position GetAdvisorPosition() => new After("HEAD_IN_THE_CLOUDS");
    }
}
