using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.LivingWoodPlanks
{
    public class PlanksPanel : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture/LivingWoodPlanks", Name);
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 50;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.maxStack = Terraria.Item.CommonMaxStack;
            Item.rare = ItemRarityID.Blue;
            //Item.value = Item.GetStoreValue();
            Item.DefaultToPlaceableTile(ModContent.TileType<PlanksPanelTile>());
        }

        public override void AddRecipes()
        {
            CreateRecipe(4)
                .AddIngredient(ModContent.ItemType<Materials.Planks>())
                .AddTile(TileID.Sawmill)
                .Register();

            CreateRecipe()
                .AddIngredient<PlanksPanelWallItem>(4)
                .Register();

            CreateRecipe()
                .AddIngredient<PlanksPanelFence>(4)
                .Register();
        }
    }

    public class PlanksPanelTile : ModTile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture/LivingWoodPlanks", Name);
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileBlendAll[Type] = true;
            Main.tileBlockLight[Type] = true;
            DustType = DustID.WoodFurniture;
            VanillaFallbackOnModDeletion = TileID.LivingWood;
            AddMapEntry(new Color(77, 58, 44));
        }
    }
}
