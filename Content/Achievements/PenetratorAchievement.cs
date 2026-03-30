using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Weapons.FinalUpgrades;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Achievements
{
    public class PenetratorAchievement : ModAchievement
    {
        public override string TextureName => FargoAssets.GetAssetString("Content/Achievements", "SoulsAchievements");

        public override int Index => 13;

        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(Terraria.Achievements.AchievementCategory.Collector);

            AddItemCraftCondition(ModContent.ItemType<Penetrator>());
        }
    }
}
