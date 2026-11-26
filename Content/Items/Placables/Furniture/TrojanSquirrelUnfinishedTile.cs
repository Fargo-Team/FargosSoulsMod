using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace FargowiltasSouls.Content.Items.Placables.Furniture
{
    public class TrojanSquirrelUnfinished : SoulsItem
    {
        public override bool IsLoadingEnabled(Mod mod) => false;
        public override string Texture => FargoTexture.Content.Items.Placables.Furniture.TrojanSquirrelUnfinished.KEY;

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<TrojanSquirrelUnfinishedTile>());
            Item.width = 75;
            Item.height = 47;
            Item.maxStack = Terraria.Item.CommonMaxStack;
            Item.rare = ItemRarityID.White;
        }
    }
    public class TrojanSquirrelUnfinishedTile : ModTile
    {
        public override bool IsLoadingEnabled(Mod mod) => false;
        public override string Texture => FargoTexture.Content.Items.Placables.Furniture.TrojanSquirrelUnfinishedTile.KEY;
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = true;

            TileID.Sets.DisableSmartCursor[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3Wall);
            TileObjectData.newTile.Width = 9;
            TileObjectData.newTile.Height = 14;
            TileObjectData.newTile.Origin = new(4, 7);
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinateHeights = [16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16, 16];
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.AnchorWall = false;
            TileObjectData.newTile.AnchorBottom = AnchorData.Empty;
            TileObjectData.addTile(Type);

            DustType = DustID.WoodFurniture;
            AddMapEntry(new Color(99, 50, 30), Language.GetText("MapObject.Painting"));
        }

    }

}
