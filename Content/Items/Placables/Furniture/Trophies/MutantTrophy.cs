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
            AnimationFrameHeight = 54;
        }

        public override void AnimateTile(ref int frame, ref int frameCounter)
        {
            if (++frameCounter >= 6)
            {
                frameCounter = 0;
                frame++;
                frame %= 5;
            }
        }
    }
}