using FargowiltasSouls.Assets.Textures;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.WorldGeneration.SquirrelWorkshop;

public class SquirrelWorkshopBiome : ModBiome
{
    public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
    public override LocalizedText DisplayName => Language.GetText("Mods.FargowiltasSouls.UI.Biomes.SquirrelWorkshop");

    public override string BestiaryIcon => FargoTexture.UI.BestiaryIcons.SquirrelWorkshopBestiaryIcon.KEY;

    public override string MapBackground => FargoTexture.UI.MapBackgrounds.SquirrelWorkshopMapBackground.KEY;

    public override string BackgroundPath => FargoTexture.UI.MapBackgrounds.SquirrelWorkshopMapBackground.KEY;


    //public override int Music => base.Music;

    public override bool IsBiomeActive(Player player)
    {
        return base.IsBiomeActive(player);
    }
}

