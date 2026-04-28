using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Weapons.FinalUpgrades;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Achievements.Obtainment
{
    public class SparklingLoveAchievement : ModAchievement
    {
        public override string TextureName => FargoAssets.GetAssetString("Content/Achievements", "ObtainmentAchievements");

        public override int Index => 5;

        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(Terraria.Achievements.AchievementCategory.Collector);

            AddItemCraftCondition(ModContent.ItemType<SparklingLove>());
        }

        //public override Position GetDefaultPosition() => new After("GET_TERRASPARK_BOOTS");
    }
}
