using FargowiltasSouls.Content.Tiles.Furniture.Paintings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Paintings
{
    public class Squirrelisa : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Placables.Furniture.Paintings.Squirrelisa.KEY;
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<SquirrelisaTile>());
        }
    }
}
