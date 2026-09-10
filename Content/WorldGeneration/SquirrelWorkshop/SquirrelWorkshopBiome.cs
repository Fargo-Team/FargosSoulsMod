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

    public override string BestiaryIcon => FargoAssets.GetAssetString("UI/BestiaryIcons", "SquirrelWorkshopBestiaryIcon");

    public override string MapBackground => FargoAssets.GetAssetString("UI/MapBackgrounds", "SquirrelWorkshopMapBackground");

    public override string BackgroundPath => FargoAssets.GetAssetString("UI/MapBackgrounds", "SquirrelWorkshopMapBackground");


    //public override int Music => base.Music;

    public override bool IsBiomeActive(Player player)
    {
        return base.IsBiomeActive(player);
    }
}

