using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Relics
{
    public class LifelightRelic : BaseRelic
    {
        protected override int TileType => ModContent.TileType<LifelightRelicTile>();
    }
    [LegacyName("LifelightRelic")]
    public class LifelightRelicTile : BaseRelicTile
    {
        protected override int ItemType => ModContent.ItemType<Items.Placables.Furniture.Relics.LifelightRelic>();
    }
}
