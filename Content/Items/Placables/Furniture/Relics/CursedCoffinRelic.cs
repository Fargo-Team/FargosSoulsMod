using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Relics
{
    public class CursedCoffinRelic : BaseRelic
    {
        protected override int TileType => ModContent.TileType<CursedCoffinRelicTile>();

    }

    [LegacyName("CursedCoffinRelic")]
    public class CursedCoffinRelicTile : BaseRelicTile
    {
        protected override int ItemType => ModContent.ItemType<Items.Placables.Furniture.Relics.CursedCoffinRelic>();
    }
}
