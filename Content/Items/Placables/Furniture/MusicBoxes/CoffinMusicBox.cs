using FargowiltasSouls.Content.Tiles.Furniture.MusicBoxes;
using FargowiltasSouls.Core;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.MusicBoxes
{
    public class CoffinMusicBox : MusicBoxSystem.MusicBoxItem
    {
        public override void SetStaticDefaults()
        {
            if (ModLoader.TryGetMod("FargowiltasMusic", out Mod musicMod))
            {
                MusicLoader.AddMusicBox(
                    Mod,
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/ShiftingSands"),
                    ModContent.ItemType<CoffinMusicBox>(),
                    ModContent.TileType<CoffinMusicBoxSheet>());
            }
            base.SetStaticDefaults();
        }

        public override void SetDefaults()
        {
            Item.DefaultToMusicBox(ModContent.TileType<CoffinMusicBoxSheet>(), 0);
        }
    }
}
