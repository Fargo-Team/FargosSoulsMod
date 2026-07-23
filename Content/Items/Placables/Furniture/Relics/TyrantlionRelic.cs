using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Relics
{
    public class TyrantlionRelic : BaseRelic
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        protected override int TileType => ModContent.TileType<TyrantlionRelicTile>();
    }
    public class TyrantlionRelicTile : BaseRelicTile
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        protected override int ItemType => ModContent.ItemType<TyrantlionRelic>();
    }
}
