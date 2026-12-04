using FargowiltasSouls.Content.SquirrelWorkshop.Tiles;
using FargowiltasSouls.Core;
using SpiritReforged.Common.ItemCommon.Pins;
using SpiritReforged.Common.WorldGeneration.PointOfInterest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace FargowiltasSouls.Content.SquirrelWorkshop.ModCompatability
{
    [JITWhenModsEnabled(CrossMod.SpiritReforged.Name)]
    [ExtendsFromMod(CrossMod.SpiritReforged.Name)]
    public class SquirrelWorkshopPin : PinItem
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.SquirrelWorkshop.ModCompatability.SquirrelWorkshopPin.KEY;
        public override string MapTexture => FargoTexture.Content.SquirrelWorkshop.ModCompatability.SquirrelWorkshopPinMap.KEY;
    }

    [JITWhenModsEnabled(CrossMod.SpiritReforged.Name)]
    [ExtendsFromMod(CrossMod.SpiritReforged.Name)]
    public class SquirrelWorkshopInterest : InterestDefinition
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override void SetStaticDefaults()
        {
            string key = LocalizationReferences.Mods.FargowiltasSouls.CrossMod.SpiritReforged.Cartographer.KEY + ".SquirrelWorkshop";
            DiscoveryText = [Language.GetText(key + "1"), Language.GetText(key + "2")];
        }
        public override int[] PinTypes => [ModContent.ItemType<SquirrelWorkshopPin>()];


        public override bool IsInterestAt(int x, int y, HashSet<string> placedInterests)
        {
            Tile tile = Main.tile[x, y];

            if (tile.TileType == ModContent.TileType<TentTile>() && TileObjectData.IsTopLeft(tile))
                return true;

            return false;
        }

    }
}
