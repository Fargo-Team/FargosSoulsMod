using FargowiltasSouls.Assets.Textures;
using Terraria.Achievements;
using Terraria.GameContent.Achievements;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Achievements.Gameplay
{
    public class SuperAttackAchievement : ModAchievement
    {
        public override string TextureName => FargoTexture.Content.Achievements.GameplayAchievements.KEY;

        public override int Index => 2;

        public CustomFlagCondition Condition { get; private set; }

        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(AchievementCategory.Challenger);

            Condition = AddCondition("SuperAttackAchievementCondition");
        }

        public override Position GetDefaultPosition() => new Before("EYE_ON_YOU");
    }
}
