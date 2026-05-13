using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Relics
{
    public class WillChampionRelic : BaseRelic
    {
        protected override int TileType => ModContent.TileType<WillChampionRelicTile>();
    }
    [LegacyName("WillChampionRelic")]
    public class WillChampionRelicTile : BaseRelicTile
    {
        protected override int ItemType => ModContent.ItemType<Items.Placables.Furniture.Relics.WillChampionRelic>();
    }
}
