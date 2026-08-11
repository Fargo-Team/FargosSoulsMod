using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Relics
{
    public class MutantRelic : BaseRelic, IFloatingLootItem
    {
        protected override int TileType => ModContent.TileType<MutantRelicTile>();
    }
    [LegacyName("MutantRelic")]
    public class MutantRelicTile : BaseRelicTile
    {
        protected override int ItemType => ModContent.ItemType<Items.Placables.Furniture.Relics.MutantRelic>();
    }
}
