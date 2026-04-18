using FargowiltasSouls.Content.Items.Placables.Furniture.Relics;
using FargowiltasSouls.Content.Tiles.Furniture.Relics;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Relics
{
    public class AbomRelic : BaseRelic
    {
        protected override int TileType => ModContent.TileType<Tiles.Furniture.Relics.AbomRelic>();
    }
}
