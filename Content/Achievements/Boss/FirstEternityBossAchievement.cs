using FargowiltasSouls.Assets.Textures;
using Terraria.GameContent.Achievements;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Achievements.Boss
{
    public class FirstEternityBossAchievement : ModAchievement
    {
        public override string TextureName => FargoAssets.GetAssetString("Content/Achievements", "BossAchievements");

        public override int Index => 1;

        public CustomFlagCondition Condition { get; private set; }

        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(Terraria.Achievements.AchievementCategory.Slayer);

            Condition = AddCondition("EternityModeCheck");
        }

        public override Position GetDefaultPosition() => new After("EYE_ON_YOU");
    }
}
