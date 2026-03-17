using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Tiles
{
    public class LivingWoodPlanksTile : ModTile
    {
    public override string Texture => FargoAssets.GetAssetString("Content/Tiles", Name);
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileBlockLight[Type] = true;
            DustType = DustID.WoodFurniture;
            VanillaFallbackOnModDeletion = TileID.LivingWood;
            AddMapEntry(new Color(77, 58, 44));
        }
        public override void PostTileFrame(int i, int j, int up, int down, int left, int right, int upLeft, int upRight, int downLeft, int downRight)
        {
            Tile t = Main.tile[i, j];
            // god i wish there was a better way to do this
            if (i % 2 == 0)
            {
                t.TileFrameX += 288;
            }
            else if (i % 3 == 0)
            {
                t.TileFrameY += 270;
            }
            else if (i % 5 == 0)
            {
                t.TileFrameY += 270;
            }
            else if (i % 1 == 0)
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
