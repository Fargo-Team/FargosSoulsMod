using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace FargowiltasSouls.Content.Tiles.Furniture.Paintings
{
    public class MainframePaintingSheet : ModTile
    {
        public override string Texture => FargoTexture.Content.Tiles.Furniture.Paintings.MainframePaintingSheet.KEY;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = true;
            Main.tileSpelunker[Type] = true;
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3Wall);
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.StyleWrapLimit = 36;
            TileObjectData.addTile(Type);
            DustType = DustID.WoodFurniture;
        }
    }
}