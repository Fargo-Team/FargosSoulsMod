using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Trophies
{
    public class AbomTrophy : BaseTrophy, IFloatingLootItem
    {
        protected override int TileType => ModContent.TileType<AbomTrophyTile>();
    }
    [LegacyName("AbomTrophy")]
    public class AbomTrophyTile : BaseTrophyTile
    {
        protected override int ItemType => ModContent.ItemType<AbomTrophy>();
    }
}