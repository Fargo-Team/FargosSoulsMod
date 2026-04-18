using FargowiltasSouls.Assets.Textures;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Relics
{
    [LegacyName("ShadowChampionRelic")]
    public class DeathChampionRelic : BaseRelic
    {
        protected override int TileType => ModContent.TileType<Tiles.Furniture.Relics.DeathChampionRelic>();
    }
}
