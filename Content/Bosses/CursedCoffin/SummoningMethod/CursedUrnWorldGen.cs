using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace FargowiltasSouls.Content.Bosses.CursedCoffin.SummoningMethod
{
    public class CursedUrnWorldGen : ModSystem
    {
        public static bool TryPlacingUrns()
        {
            int urnAmount = 6 + WorldGen.GetWorldSize() * 2; // 6/8/10 for small/medium/large
            int tries = 0;
            int successes = 0;
            do
            {
                if (successes >= urnAmount)
                    return true;
                int i = WorldGen.genRand.Next(GenVars.UndergroundDesertLocation.Left, GenVars.UndergroundDesertLocation.Right);

                int j = WorldGen.genRand.Next((int)(Main.worldSurface), (int)(GenVars.UndergroundDesertLocation.Bottom));
                Point point = new(i, j);

                // drill until we find surface
                for (int it = 0; it <= 10; it++)
                {
                    Tile tile = Framing.GetTileSafely(point.X, point.Y);
                    Tile tileAbove = Framing.GetTileSafely(point.X, point.Y - 1);
                    if (tile.HasUnactuatedTile) // in ground
                    {
                        if (tileAbove.HasUnactuatedTile)
                            point.Y -= 1; // go up
                        else
                            break; // good
                    }
                    else // in air
                    {
                        point.Y += 1; // go down
                    }
                }

                // check for good conditions
                bool CheckGroundTile(int x, int y)
                {
                    Tile tile = Framing.GetTileSafely(x, y);
                    if (WorldGen.SolidOrSlopedTile(tile) && (tile.TileType == TileID.Sand || tile.TileType == TileID.HardenedSand || tile.TileType == TileID.Sandstone || tile.TileType == TileID.FossilOre))
                        return true;
                    return false;
                }
                bool CheckAirTile(int x, int y)
                {
                    Tile tile = Framing.GetTileSafely(x, y);
                    if (!tile.HasTile)
                        return true;
                    return false;
                }
                bool good = true;
                for (int xOffset = 0; xOffset <= 1; xOffset++)
                {
                    good &= CheckGroundTile(point.X + xOffset, point.Y);
                    if (good)
                    {
                        Tile tileToUnslope = Main.tile[point.X + xOffset, point.Y];
                        tileToUnslope.Slope = 0;
                    }

                    for (int yOffset = 1; yOffset <= 3; yOffset++)
                    {
                        good &= CheckAirTile(point.X + xOffset, point.Y - yOffset);
                        if (good)
                            WorldGen.KillTile(point.X + xOffset, point.Y - yOffset);
                        else
                            break;
                    }
                    if (!good)
                        break;
                }
                if (good)
                {
                    WorldGen.PlaceTile(point.X, point.Y - 1, ModContent.TileType<CursedUrnTile>(), false, true);
                    Tile checkTile = Framing.GetTileSafely(point.X, point.Y - 1);
                    if (checkTile.TileType == ModContent.TileType<CursedUrnTile>()) // succeeded!
                        successes++;
                }



            } while (tries <= 20000);
            return false;
        }

        public override void PostWorldGen()
        {
            TryPlacingUrns();
        }

    }
}
