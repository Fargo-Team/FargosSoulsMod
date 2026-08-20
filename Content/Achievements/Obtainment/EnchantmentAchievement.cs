using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using System.Collections.Generic;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Achievements.Obtainment
{
    public class EnchantmentAchievement : ModAchievement
    {
        public override string TextureName => FargoAssets.GetAssetString("Content/Achievements", "ObtainmentAchievements");

        public override int Index => 0;

        public override void SetStaticDefaults()
        {
            Achievement.SetCategory(Terraria.Achievements.AchievementCategory.Collector);
            List<int> allEnchants = [];
            for (int i = 0; i < ContentSamples.ItemsByType.Count; i++)
            {
                if (ContentSamples.ItemsByType[i].ModItem is BaseEnchant)
                    allEnchants.Add(i);
            }
            AddItemCraftCondition("CraftEnchantmentCondition", allEnchants.ToArray());
        }

        public override Position GetDefaultPosition() => new Before("EYE_ON_YOU");
        public override Position GetAdvisorPosition() => new Before("EYE_ON_YOU");
    }
}
