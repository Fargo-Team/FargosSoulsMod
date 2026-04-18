using Terraria.ModLoader;
using Terraria;
using FargowiltasSouls.Core;
using Terraria.ID;
using FargowiltasSouls.Content.Tiles.Furniture.MusicBoxes;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.MusicBoxes
{
    public class MainMenuMusicBox : MusicBoxSystem.MusicBoxItem
    {
        public override void SetStaticDefaults()
        {
            if (ModLoader.TryGetMod("FargowiltasMusic", out Mod musicMod))
            {
                MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(musicMod, "Assets/Music/Nein"), ModContent.ItemType<MainMenuMusicBox>(), ModContent.TileType<MainMenuMusicBoxSheet>());
            }
            base.SetStaticDefaults();
        }

        public override void SetDefaults()
        {
            Item.DefaultToMusicBox(ModContent.TileType<MainMenuMusicBoxSheet>(), 0);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<Masochist>(), 1)
                .AddIngredient(ItemID.MusicBox, 1)
                .Register();
        }
    }
}
