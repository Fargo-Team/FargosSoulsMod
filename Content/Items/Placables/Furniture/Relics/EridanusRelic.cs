using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Relics
{
    public class EridanusRelic : BaseRelic, IFloatingLootItem
    {
        protected override int TileType => ModContent.TileType<EridanusRelicTile>();
    }

    [LegacyName("EridanusRelic")]
    public class EridanusRelicTile : BaseRelicTile
    {
        protected override int ItemType => ModContent.ItemType<Items.Placables.Furniture.Relics.EridanusRelic>();
    }
}
