using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.SquirrelWorkshop.Tiles
{
    public class TermiteWood : ModTile
    {
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.Tiles.TermiteWood.KEY;
        public override void SetStaticDefaults()
        {   
            Main.tileSolid[Type] = true;
            Main.tileMerge[TileID.LivingWood][Type] = true;
            Main.tileMerge[Type][TileID.LivingWood] = true;
            Main.tileMerge[TileID.LeafBlock][Type] = true;
            Main.tileMerge[Type][TileID.LeafBlock] = true;
            Main.tileBlockLight[Type] = true;
            DustType = DustID.t_LivingWood;

            MineResist = 0.5f;
            AddMapEntry(new(151, 107, 75));
        }
    }
}
