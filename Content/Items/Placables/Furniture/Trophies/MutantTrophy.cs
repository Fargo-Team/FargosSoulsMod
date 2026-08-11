using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Trophies
{
    public class MutantTrophy : BaseTrophy, IFloatingLootItem
    {
        protected override int TileType => ModContent.TileType<MutantTrophyTile>();
    }
    [LegacyName("MutantTrophy")]
    public class MutantTrophyTile : BaseTrophyTile
    {
        protected override int ItemType => ModContent.ItemType<MutantTrophy>();

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
    }
}