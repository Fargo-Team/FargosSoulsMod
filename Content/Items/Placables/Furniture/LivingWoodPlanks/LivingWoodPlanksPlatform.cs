using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Tiles.Furniture.LivingWoodPlanks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.LivingWoodPlanks
{
    public class LivingWoodPlanksPlatform : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture/LivingWoodPlanks", Name);

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 200;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.Furniture.LivingWoodPlanks.LivingWoodPlanksPlatform>());
            Item.width = 8;
            Item.height = 10;
        }

        public override void AddRecipes()
        {
            CreateRecipe(2)
                .AddIngredient<Materials.LivingWoodPlanks>()
                .Register();
        }
    }
}
