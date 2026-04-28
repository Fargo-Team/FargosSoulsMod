using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Relics
{
    public class NatureChampionRelic : BaseRelic
    {
        protected override int TileType => ModContent.TileType<NatureChampionRelicTile>();
    }
    [LegacyName("NatureChampionRelic")]
    public class NatureChampionRelicTile : BaseRelicTile
    {
        protected override int ItemType => ModContent.ItemType<Items.Placables.Furniture.Relics.NatureChampionRelic>();
    }
}
