using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Relics
{
    public class EscarghostRelic : BaseRelic
    {
        protected override int TileType => ModContent.TileType<EscarghostRelicTile>();
    }

    public class EscarghostRelicTile : BaseRelicTile
    {
        protected override int ItemType => ModContent.ItemType<EscarghostRelic>();
    }
}
