using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Content.Items.Materials;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace FargowiltasSouls.Content.SquirrelWorkshop.Tiles
{
    public class TheCreationOfSquirrel : SoulsItem
    {
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.Tiles.TheCreationOfSquirrel.KEY;
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<TheCreationOfSquirrelTile>());
            Item.value = Item.sellPrice(0, 0, 10);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<Planks>(), 6)
                .AddIngredient(ItemID.Silk, 12)
                .AddTile(TileID.Sawmill)
                .Register();
        }
    }

    public class TheCreationOfSquirrelTile : ModTile
    {
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.Tiles.TheCreationOfSquirrelTile.KEY;

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = true;

            TileID.Sets.DisableSmartCursor[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3Wall);
            TileObjectData.newTile.Width = 6;
            TileObjectData.newTile.Height = 4;
            TileObjectData.newTile.Origin = new(2, 1);
            TileObjectData.newTile.CoordinateHeights = [16, 16, 16, 16];
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.StyleWrapLimit = 36;
            TileObjectData.addTile(Type);

            DustType = DustID.WoodFurniture;
            AddMapEntry(new Color(99, 50, 30), Language.GetText("MapObject.Painting"));
        }
    }
}
