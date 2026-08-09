using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Relics
{
    public class TrojanSquirrelRelic : BaseRelic
    {
        protected override int TileType => ModContent.TileType<TrojanSquirrelRelicTile>();
    }
    [LegacyName("TrojanSquirrelRelic")]
    public class TrojanSquirrelRelicTile : BaseRelicTile
    {
        protected override int ItemType => ModContent.ItemType<Items.Placables.Furniture.Relics.TrojanSquirrelRelic>();
    }
}
