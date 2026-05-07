using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Trophies
{
    public class CursedCoffinTrophy : BaseTrophy
    {
        protected override int TileType => ModContent.TileType<CursedCoffinTrophyTile>();
    }

    public class CursedCoffinTrophyTile : BaseTrophyTile
    {
        protected override int ItemType => ModContent.ItemType<CursedCoffinTrophy>();

    }
}