using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Relics
{
    public class TimberChampionRelic : BaseRelic
    {
        protected override int TileType => ModContent.TileType<TimberChampionRelicTile>();
    }
    [LegacyName("TimberChampionRelic")]
    public class TimberChampionRelicTile : BaseRelicTile
    {
        protected override int ItemType => ModContent.ItemType<Items.Placables.Furniture.Relics.TimberChampionRelic>();
    }
}
