using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Achievements.Obtainment
{
    public class ForceAchievement : ModAchievement
    {
        public override string TextureName => FargoAssets.GetAssetString("Content/Achievements", "ObtainmentAchievements");

        public override int Index => 1;

        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(Terraria.Achievements.AchievementCategory.Collector);

            AddItemCraftCondition("CraftForceCondition",
                [
                ModContent.ItemType<TimberForce>(),
                ModContent.ItemType<TerraForce>(),
                ModContent.ItemType<EarthForce>(),
                ModContent.ItemType<LifeForce>(),
                ModContent.ItemType<DeathForce>(),
                ModContent.ItemType<WillForce>(),
                ModContent.ItemType<NatureForce>(),
                ModContent.ItemType<SpiritForce>(),
                ModContent.ItemType<CosmoForce>(),
                ]);
        }

        public override Position GetDefaultPosition() => new After("CHAMPION_OF_TERRARIA");
        public override Position GetAdvisorPosition() => new After("CHAMPION_OF_TERRARIA");
    }
}

