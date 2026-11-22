using FargowiltasSouls.Content.Items.Placables.Furniture.Relics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace FargowiltasSouls.Content.Bosses.DragonSnatcher.Drops
{
    public class DragonSnatcherRelic : BaseRelic 
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.Bosses.DragonSnatcher.Drops.DragonSnatcherRelic.KEY;
        protected override int TileType => ModContent.TileType<DragonSnatcherRelicTile>();
    }

    public class DragonSnatcherRelicTile : BaseRelicTile 
    {
        protected override string RelicTextureName => FargoTexture.Content.Bosses.DragonSnatcher.Drops.DragonSnatcherRelicTile.KEY;
        protected override int ItemType => ModContent.ItemType<DragonSnatcherRelic>(); 
    }
}
