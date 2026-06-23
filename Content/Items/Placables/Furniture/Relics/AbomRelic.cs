using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Relics
{
    public class AbomRelic : BaseRelic, IFloatingLootItem
    {
        protected override int TileType => ModContent.TileType<AbomRelicTile>();
    }

    [LegacyName("AbomRelic")]
    public class AbomRelicTile : BaseRelicTile
    {
        protected override int ItemType => ModContent.ItemType<AbomRelic>();
    }
}
