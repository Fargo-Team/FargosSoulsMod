using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Achievements.Obtainment;
using System.Collections.Generic;
using Terraria.GameContent.Achievements;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Achievements.Gameplay
{
    public class PerfectParryAchievement : ModAchievement
    {
        public override string TextureName => FargoAssets.GetAssetString("Content/Achievements", "GameplayAchievements");

        public override int Index => 1;

        public CustomFlagCondition Condition { get; private set; }

        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(Terraria.Achievements.AchievementCategory.Challenger);

            Condition = AddCondition("PerfectParryAchievementCondition");
        }

        public override Position GetDefaultPosition() => new Before("EYE_ON_YOU");
        public override IEnumerable<Position> GetModdedConstraints()
        {
            yield return new After(ModContent.GetInstance<EnchantmentAchievement>());
        }
    }
}
