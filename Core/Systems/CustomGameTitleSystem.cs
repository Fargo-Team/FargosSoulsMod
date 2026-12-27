/*
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Core.Systems
{
    [Autoload(Side = ModSide.Client)]
    public class CustomGameTitleSystem : ModSystem
    {
        private string? oldGameTitle;

        public override void PostSetupContent() // does not support vanilla and other mods titles, just in case.
        {
            var filter = Lang.CreateDialogFilter("Mods.FargowiltasSouls.GameTitles");
            var chosenTitle = Language.SelectRandom(filter, Main.rand).Value;

            oldGameTitle = Main.instance.Window.Title;
            Main.instance.Window.Title = chosenTitle;
        }

        public override void Unload()
        {
            oldGameTitle ??= Lang.GetRandomGameTitle();
            Main.instance.Window.Title = oldGameTitle;

            oldGameTitle = null;
        }
    }
}
*/