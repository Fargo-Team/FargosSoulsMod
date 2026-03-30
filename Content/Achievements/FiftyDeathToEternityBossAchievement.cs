using FargowiltasSouls.Assets.Textures;
using Terraria.GameContent.Achievements;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Achievements
{
    public class FiftyDeathToEternityBossAchievement : ModAchievement
    {
        public override string TextureName => FargoAssets.GetAssetString("Content/Achievements", "SoulsAchievements");

        public override int Index => 0;

        public CustomIntCondition IntCondition { get; private set; }

        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(Terraria.Achievements.AchievementCategory.Challenger);

            IntCondition = AddIntCondition("50DeathsCondition", 50);
        }

        public override Position GetDefaultPosition() => new Before("EYE_ON_YOU");
    }
}
