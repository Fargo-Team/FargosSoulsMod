using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Trophies
{
    public class DeviTrophy : BaseTrophy
    {
        protected override int TileType => ModContent.TileType<DeviTrophyTile>();
    }
    [LegacyName("DeviTrophy")]
    public class DeviTrophyTile : BaseTrophyTile
    {
        protected override int ItemType => ModContent.ItemType<DeviTrophy>();

    }
}