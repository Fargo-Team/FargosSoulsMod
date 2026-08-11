using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Relics
{
    public class EarthChampionRelic : BaseRelic
    {
        protected override int TileType => ModContent.TileType<EarthChampionRelicTile>();
    }

    [LegacyName("EarthChampionRelic")]
    public class EarthChampionRelicTile : BaseRelicTile
    {
        protected override int ItemType => ModContent.ItemType<Items.Placables.Furniture.Relics.EarthChampionRelic>();
    }
}
