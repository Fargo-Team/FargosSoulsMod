using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Relics
{
    public class BaronRelic : BaseRelic
    {
        protected override int TileType => ModContent.TileType<BaronRelicTile>();
    }

    [LegacyName("BaronRelic")]
    public class BaronRelicTile : BaseRelicTile
    {
        protected override int ItemType => ModContent.ItemType<Items.Placables.Furniture.Relics.BaronRelic>();
    }
}
