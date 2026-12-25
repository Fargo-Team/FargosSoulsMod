using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.LivingWoodPlanks
{
    public class PlanksPanel : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Placables.Furniture.LivingWoodPlanks.PlanksPanel.KEY;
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
        public override string Texture => FargoTexture.Content.Items.Placables.Furniture.LivingWoodPlanks.PlanksPanelTile.KEY;
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileMerge[TileID.LivingWood][Type] = true;
            Main.tileMerge[Type][TileID.LivingWood] = true;
            Main.tileMerge[TileID.LeafBlock][Type] = true;
            Main.tileMerge[Type][TileID.LeafBlock] = true;
            Main.tileMerge[TileID.GrayBrick][Type] = true;
            Main.tileMerge[Type][TileID.GrayBrick] = true;

            Main.tileMerge[TileID.Dirt][Type] = true;
            Main.tileMerge[Type][TileID.Dirt] = true;

            //Main.tileMerge[TileID.Grass][Type] = true;
            //Main.tileMerge[Type][TileID.Grass] = true;
            Main.tileMerge[ModContent.TileType<PlanksTile>()][Type] = true;
            Main.tileBlockLight[Type] = true;

            DustType = DustID.WoodFurniture;
            VanillaFallbackOnModDeletion = TileID.LivingWood;
            AddMapEntry(new Color(77, 58, 44));
        }
    }
}
