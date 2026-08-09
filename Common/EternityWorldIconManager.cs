using Daybreak.Common.Features.InfoIcons;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Core.Systems;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Common
{
    public class EternityWorldIcon : WorldIcon
    {
        public override string Texture => FargoAssets.GetAssetString("UI", "EternityModeIcon");
        public override LocalizedText Description => Language.GetText("Mods.FargowiltasSouls.UI.EternityEnabled");
        public override bool IsVisible(WorldFileData worldFile)
        {
            if (worldFile.TryGetHeaderData<WorldIconManager>(out TagCompound tags))
            {
                if (!tags.TryGet("MasochistWorld", out bool masochist) || !masochist)
                    return tags.TryGet("EternityWorld", out bool eternity) && eternity;
            }
            return false;
        }
    }
    public class MasochistWorldIcon : WorldIcon
    {
        public override string Texture => FargoAssets.GetAssetString("UI", "MasochistModeIcon");
        public override LocalizedText Description => Language.GetText("Mods.FargowiltasSouls.UI.MasochistEnabled");
        public override bool IsVisible(WorldFileData worldFile)
        {
            if (worldFile.TryGetHeaderData<WorldIconManager>(out TagCompound tags))
            {
                return tags.TryGet("MasochistWorld", out bool masochist) && masochist;
            }
            return false;
        }
    }

    public class WorldIconManager : ModSystem
    {
        public override void SaveWorldHeader(TagCompound tag)
        {
            tag["EternityWorld"] = WorldSavingSystem.EternityMode;
            tag["MasochistWorld"] = WorldSavingSystem.MasochistModeReal;
        }
    }
}
