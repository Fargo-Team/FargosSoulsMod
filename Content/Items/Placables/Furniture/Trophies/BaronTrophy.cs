using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Trophies
{
    public class BaronTrophy : BaseTrophy
    {
        protected override int TileType => ModContent.TileType<BaronTrophyTile>();
    }
    [LegacyName("BaronTrophy")]
    public class BaronTrophyTile : BaseTrophyTile
    {
        protected override int ItemType => ModContent.ItemType<BaronTrophy>();
    }
}