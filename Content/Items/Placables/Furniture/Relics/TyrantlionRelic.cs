using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Relics
{
    public class TyrantlionRelic : BaseRelic
    {
        protected override int TileType => ModContent.TileType<TyrantlionRelicTile>();
    }
    public class TyrantlionRelicTile : BaseRelicTile
    {
        protected override int ItemType => ModContent.ItemType<TyrantlionRelic>();
    }
}
