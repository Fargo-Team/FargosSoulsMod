using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Relics
{
    public class DeviRelic : BaseRelic
    {
        protected override int TileType => ModContent.TileType<DeviRelicTile>();
    }

    [LegacyName("DeviRelic")]
    public class DeviRelicTile : BaseRelicTile
    {
        protected override int ItemType => ModContent.ItemType<Items.Placables.Furniture.Relics.DeviRelic>();
    }
}
