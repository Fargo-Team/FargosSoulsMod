using FargowiltasSouls.Content.Tiles.Furniture.MusicBoxes;
using FargowiltasSouls.Core;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.MusicBoxes
{
    public class TrojanMusicBox : MusicBoxSystem.MusicBoxItem
    {
        public override void SetStaticDefaults()
        {
            if (ModLoader.TryGetMod("FargowiltasMusic", out Mod musicMod))
            {
                MusicLoader.AddMusicBox(
                    Mod,
                    MusicLoader.GetMusicSlot(musicMod, "Assets/Music/TrojanSquirrel"),
                    ModContent.ItemType<TrojanMusicBox>(),
                    ModContent.TileType<TrojanMusicBoxSheet>());
            }
            base.SetStaticDefaults();
        }
        public override void SetDefaults()
        {
            Item.DefaultToMusicBox(ModContent.TileType<TrojanMusicBoxSheet>(), 0);
        }
    }
}
