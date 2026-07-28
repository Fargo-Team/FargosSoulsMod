using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.BanishedBaron
{
    public class BaronWeatherRadioChange : GlobalInfoDisplay
    {
        public override void ModifyDisplayParameters(InfoDisplay currentDisplay, ref string displayValue, ref string displayName, ref Color displayColor, ref Color displayShadowColor)
        {
            if (currentDisplay.Type == InfoDisplay.WeatherRadio.Type)
            {
                int baron = NPC.FindFirstNPC(ModContent.NPCType<BanishedBaron>());
                if (!baron.IsWithinBounds(Main.maxNPCs))
                    return;

                NPC npc = Main.npc[baron];
                
                var instance = npc.ModNPC as BanishedBaron;
                if (instance != null && instance.Phase == 2)
                {
                    if (currentDisplay == InfoDisplay.WeatherRadio)
                    {
                        displayValue = Language.GetTextValue("Mods.FargowiltasSouls.NPCs.BanishedBaron.Weather");
                        int windSpeed = (int)(Main.windSpeedCurrent * 50f);
                        if (windSpeed < 0)
                            displayValue += Language.GetTextValue("GameUI.EastWind", Math.Abs(windSpeed));
                        else
                            displayValue += Language.GetTextValue("GameUI.WestWind", windSpeed);
                    }
                }
                
            }
                
        }
    }
}
