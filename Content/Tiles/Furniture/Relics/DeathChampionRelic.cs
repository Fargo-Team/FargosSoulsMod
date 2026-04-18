using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Tiles.Furniture.Relics
{
    [LegacyName("ShadowChampionRelic")]
    public class DeathChampionRelic : BaseRelic
    {
        protected override int ItemType => ModContent.ItemType<Items.Placables.Furniture.Relics.DeathChampionRelic>();
    }
}
