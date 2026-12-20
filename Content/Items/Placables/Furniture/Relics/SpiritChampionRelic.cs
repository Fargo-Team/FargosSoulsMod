using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Relics
{
    public class SpiritChampionRelic : BaseRelic
    {
        protected override int TileType => ModContent.TileType<SpiritChampionRelicTile>();
    }
    [LegacyName("SpiritChampionRelic")]
    public class SpiritChampionRelicTile : BaseRelicTile
    {
        protected override int ItemType => ModContent.ItemType<Items.Placables.Furniture.Relics.SpiritChampionRelic>();
    }
}
