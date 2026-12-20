using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Relics
{
    public class TerraChampionRelic : BaseRelic
    {
        protected override int TileType => ModContent.TileType<TerraChampionRelicTile>();
    }
    [LegacyName("TerraChampionRelic")]
    public class TerraChampionRelicTile : BaseRelicTile
    {
        protected override int ItemType => ModContent.ItemType<Items.Placables.Furniture.Relics.TerraChampionRelic>();
    }
}
