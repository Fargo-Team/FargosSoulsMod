using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Relics
{
    public class LifeChampionRelic : BaseRelic
    {
        protected override int TileType => ModContent.TileType<LifeChampionRelicTile>();
    }

    [LegacyName("LifeChampionRelic")]
    public class LifeChampionRelicTile : BaseRelicTile
    {
        protected override int ItemType => ModContent.ItemType<Items.Placables.Furniture.Relics.LifeChampionRelic>();
    }
}
