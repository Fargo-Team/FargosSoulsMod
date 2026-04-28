using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Relics
{
    [LegacyName("ShadowChampionRelic")]
    public class DeathChampionRelic : BaseRelic
    {
        protected override int TileType => ModContent.TileType<DeathChampionRelicTile>();
    }

    [LegacyName("ShadowChampionRelic", "DeathChampionRelic")]
    public class DeathChampionRelicTile : BaseRelicTile
    {
        protected override int ItemType => ModContent.ItemType<Items.Placables.Furniture.Relics.DeathChampionRelic>();
    }
}
