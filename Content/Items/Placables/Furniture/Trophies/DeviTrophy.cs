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
                frame %= 3;
            }
        }

    }
}