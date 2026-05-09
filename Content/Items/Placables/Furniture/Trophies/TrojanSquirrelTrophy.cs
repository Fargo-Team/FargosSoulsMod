using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Trophies
{
    public class TrojanSquirrelTrophy : BaseTrophy
    {
        protected override int TileType => ModContent.TileType<TrojanSquirrelTrophyTile>();
    }
    [LegacyName("TrojanSquirrelTrophy")]
    public class TrojanSquirrelTrophyTile : BaseTrophyTile
    {
        protected override int ItemType => ModContent.ItemType<TrojanSquirrelTrophy>();
    }
}