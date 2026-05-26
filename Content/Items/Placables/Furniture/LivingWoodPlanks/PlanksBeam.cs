using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.LivingWoodPlanks
{
    public class PlanksBeam : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture/LivingWoodPlanks", Name);
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 50;
        }

        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 18;
            Item.maxStack = Terraria.Item.CommonMaxStack;
            Item.rare = ItemRarityID.White;
            //Item.value = Item.GetStoreValue();
            Item.DefaultToPlaceableTile(ModContent.TileType<PlanksBeamTile>());
        }

        public override void AddRecipes()
        {
            CreateRecipe(2)
                .AddIngredient(ModContent.ItemType<Materials.Planks>())
                .AddTile(TileID.Sawmill)
                .Register();
        }
    }

    public class PlanksBeamTile : ModTile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture/LivingWoodPlanks", Name);
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = false;
            Main.tileMergeDirt[Type] = false;
            Main.tileBlockLight[Type] = false;
            TileID.Sets.IsBeam[Type] = true;
            DustType = DustID.WoodFurniture;
            VanillaFallbackOnModDeletion = TileID.LivingWood;
            AddMapEntry(new Color(102, 75, 56));
        }

        public override void PostTileFrame(int i, int j, int up, int down, int left, int right, int upLeft, int upRight, int downLeft, int downRight)
        {
            Tile tile = Main.tile[i, j];

            if (WorldGen.genRand.NextBool(2) && (i + j) % 2 == 0 && tile.TileFrameY == 18 && tile.TileFrameX <= 162)
            {
                Point16 CustomFrameStart = new(144, 54); //the frame for where our custom tile texture begins

                tile.TileFrameX = (short)(CustomFrameStart.X + 18);
                tile.TileFrameY = (short)(CustomFrameStart.Y + 18);
            }
        }
    }
}
