using FargowiltasSouls.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Core
{
    public class WorldSelectionDifficultySystem : ModSystem
    {
        public override void Load()
        {
            On_AWorldListItem.GetDifficulty += On_AWorldListItem_GetDifficulty;
        }

        private void On_AWorldListItem_GetDifficulty(On_AWorldListItem.orig_GetDifficulty orig, AWorldListItem self, out string expertText, out Color gameModeColor)
        {
            orig(self, out expertText, out gameModeColor);

            if (gameModeColor == Main.creativeModeColor)
                return;

            if (self.Data.TryGetHeaderData<WorldIconManager>(out TagCompound tag))
            {   
                if (tag.ContainsKey("MasochistWorld") && tag.GetBool("MasochistWorld"))
                {
                    gameModeColor = new(51, 255, 190); // masochist color
                    expertText = Mods.FargowiltasSouls.UI.MasochistShort.GetTextValue();
                    return;
                }
                if (tag.ContainsKey("EternityWorld") && tag.GetBool("EternityWorld"))
                {
                    gameModeColor = new(0, 255, 255); // eternity color
                    expertText = Mods.FargowiltasSouls.UI.EternityShort.GetTextValue();
                }
            }
        }
    }
}
