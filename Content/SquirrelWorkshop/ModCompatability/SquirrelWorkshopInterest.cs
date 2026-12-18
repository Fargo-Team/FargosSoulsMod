using FargowiltasSouls.Content.SquirrelWorkshop.Tiles;
using FargowiltasSouls.Core;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

using MapFunc = System.Func<int, int, System.Collections.Generic.HashSet<string>, bool>;

namespace FargowiltasSouls.Content.SquirrelWorkshop.ModCompatability
{
    public class SquirrelWorkshopInterest : ILoadable
    {
        void ILoadable.Load(Mod mod)
        {
            if (!ModLoader.TryGetMod("SpiritReforged", out Mod spirit))
                return;

            string key = Mods.FargowiltasSouls.CrossMod.SpiritReforged.Cartographer.KEY + ".SquirrelWorkshop";
            LocalizedText[]? dialogue = [Language.GetText(key + "1"), Language.GetText(key + "2")];

            spirit.Call("RegisterPin", mod, "WorkshopPin", FargoTexture.Content.SquirrelWorkshop.ModCompatability.SquirrelWorkshopPin.KEY);
            spirit.Call("RegisterInterest", mod, "WorkshopInterest", (Func<int[]>)(() => [ModContent.Find<ModItem>("FargowiltasSouls/WorkshopPin").Type]), true, (MapFunc)MapWorkshop, dialogue, null);
        }

        private static bool MapWorkshop(int x, int y, HashSet<String> hasBeenPlaced)
        {
            Tile tile = Main.tile[x, y];
            return tile.TileType == ModContent.TileType<TentTile>() && TileObjectData.IsTopLeft(tile);
        }

        void ILoadable.Unload() { }
    }
}
