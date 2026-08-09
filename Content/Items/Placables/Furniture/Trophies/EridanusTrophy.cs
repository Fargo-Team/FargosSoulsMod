using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Trophies
{
    public class EridanusTrophy : BaseTrophy, IFloatingLootItem
    {
        protected override int TileType => ModContent.TileType<EridanusTrophyTile>();
    }
    [LegacyName("EridanusTrophy")]
    public class EridanusTrophyTile : BaseTrophyTile
    {
        protected override int ItemType => ModContent.ItemType<EridanusTrophy>();
    }
}