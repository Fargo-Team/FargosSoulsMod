using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Trophies
{
    public class LifelightTrophy : BaseTrophy
    {
        protected override int TileType => ModContent.TileType<LifelightTrophyTile>();
    }
    [LegacyName("LifelightTrophy")]
    public class LifelightTrophyTile : BaseTrophyTile
    {
        protected override int ItemType => ModContent.ItemType<LifelightTrophy>();
    }
}