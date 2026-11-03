using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Content.Items.Materials;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace FargowiltasSouls.Content.SquirrelWorkshop.Tiles
{
    public class SquirrelBlueprint : SoulsItem
    {
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.Tiles.SquirrelBlueprint.KEY;
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<SquirrelBlueprintTile>());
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

    public class SquirrelBlueprintTile : ModTile
    {
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.Tiles.SquirrelBlueprintTile.KEY;

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = true;

            TileID.Sets.DisableSmartCursor[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3Wall);
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Height = 6;
            TileObjectData.newTile.Origin = new(1, 2);
            TileObjectData.newTile.CoordinateHeights = [16, 16, 16, 16, 16, 16];
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.StyleWrapLimit = 36;
            TileObjectData.addTile(Type);

            DustType = DustID.WoodFurniture;
            AddMapEntry(new Color(99, 50, 30), Language.GetText("MapObject.Painting"));
        }
    }
}
