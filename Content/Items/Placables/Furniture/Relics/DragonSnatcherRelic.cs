using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Relics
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
