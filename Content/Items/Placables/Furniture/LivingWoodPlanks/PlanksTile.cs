using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.LivingWoodPlanks
{
    [LegacyName("LivingWoodPlanksTile")]
    public class PlanksTile : ModTile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture/LivingWoodPlanks", Name);
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileMerge[TileID.LivingWood][Type] = true;
            Main.tileMerge[Type][TileID.LivingWood] = true;
            Main.tileMerge[TileID.LeafBlock][Type] = true;
            Main.tileMerge[Type][TileID.LeafBlock] = true;
            Main.tileMerge[ModContent.TileType<PlanksPanelTile>()][Type] = true;
            Main.tileBlockLight[Type] = true;

            DustType = DustID.WoodFurniture;
            VanillaFallbackOnModDeletion = TileID.LivingWood;
            AddMapEntry(new Color(113, 80, 56));
        }
        public override void PostTileFrame(int i, int j, int up, int down, int left, int right, int upLeft, int upRight, int downLeft, int downRight)
        {
            Tile t = Main.tile[i, j];
            if (i % 2 == 0)
            {
                t.TileFrameX += 288;
            }
            else if (i % 5 == 0 || i % 3 == 0 || i % 1 == 0)
            {
                t.TileFrameY += 270;
            }
            else if (j % 2 == 0)
            {
                t.TileFrameY += 270;
            }
        }
    }
}
