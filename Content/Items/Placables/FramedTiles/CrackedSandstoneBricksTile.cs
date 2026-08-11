using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.FramedTiles
{
    public class CrackedSandstoneBricksTile : ModTile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/FramedTiles", Name);
        public override void SetStaticDefaults()
        {
            MinPick = 0;
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMerge[Type][TileID.SandstoneBrick] = true;
            Main.tileMerge[TileID.SandstoneBrick][Type] = true;
            AddMapEntry(new(190f / 255, 171f / 255, 94f / 255));
        }
    }
}
