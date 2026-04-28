using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Weapons.FinalUpgrades;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Achievements.Obtainment
{
    public class PenetratorAchievement : ModAchievement
    {
        public override string TextureName => FargoAssets.GetAssetString("Content/Achievements", "ObtainmentAchievements");

        public override int Index => 6;

        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(Terraria.Achievements.AchievementCategory.Collector);

            AddItemCraftCondition(ModContent.ItemType<Penetrator>());
        }
    }
}
