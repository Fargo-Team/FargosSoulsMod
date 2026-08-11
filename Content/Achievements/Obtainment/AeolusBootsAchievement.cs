using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using Terraria.Achievements;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Achievements.Obtainment
{
    public class AeolusBootsAchievement : ModAchievement
    {
        public override string TextureName => FargoAssets.GetAssetString("Content/Achievements", "ObtainmentAchievements");

        public override int Index => 3;

        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(Terraria.Achievements.AchievementCategory.Collector);

            AddItemCraftCondition(ModContent.ItemType<AeolusBoots>());
        }

        public override Position GetDefaultPosition() => new After("GET_TERRASPARK_BOOTS");
        public override Position GetAdvisorPosition() => new After("PHOTOSYNTHESIS");
    }
}
