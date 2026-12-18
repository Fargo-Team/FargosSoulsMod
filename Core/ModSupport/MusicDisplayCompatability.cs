using System;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Core.ModSupport
{
    public class MusicDisplayCompatability : ModSystem
    {
        public override void PostSetupContent()
        {
            MusicDisplay();
        }

        public void MusicDisplay()
        {
            if (FargowiltasSouls.MusicDisplay == null)
                return;

            if (FargowiltasSouls.MusicMod is not Mod musicMod)
                return;

            void AddMusic(string path, string name)
            {
                LocalizedText author = Language.GetText("Mods.FargowiltasSouls.MusicDisplay." + name + ".Author");
                LocalizedText displayName = Language.GetText("Mods.FargowiltasSouls.MusicDisplay." + name + ".DisplayName");
                FargowiltasSouls.MusicDisplay.Call("AddMusic", (short)MusicLoader.GetMusicSlot(musicMod, path), displayName, author, Mod.DisplayNameClean);
            }

            AddMusic("Assets/Music/TrojanSquirrel", "NutsAndBolts");
            AddMusic("Assets/Music/CursedCoffin", "SpiritedSands");
            AddMusic("Assets/Music/Strawberry_Sparkly_Sunrise", "SparklyStrawberrySunrise");
            AddMusic("Assets/Music/Baron", "WilloftheWaves");
            AddMusic(musicMod.Version >= Version.Parse("0.1.7.4") ? "Assets/Music/Lifelight" : "Assets/Music/LieflightNoCum", "IllustriousIlluminescence");
            AddMusic("Assets/Music/PlatinumStar", "PlatinumStar");
            AddMusic("Assets/Music/Laevateinn_P1", "Laevateinn");

            AddMusic("Assets/Music/SquirrelWorkshop", "SquirrelWorkshop");
            AddMusic("Assets/Music/Nein", "TitleTheme");
            //if (musicMod.Version >= Version.Parse("0.1.7.4"))
            //    AddMusic("Assets/Music/WillChampion", "FinalWave");
        }
    }
}
