using FargowiltasSouls.Content.Items.Placables.FramedTiles;
using FargowiltasSouls.Content.Items.Placables.Furniture;
using FargowiltasSouls.Content.Items.Placables.Furniture.Statues;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace FargowiltasSouls.Core.Systems
{
    public class WorldGenSystem : ModSystem
    {
        public static bool TryPlacingStatue(int baseCheckX, int baseCheckY)
        {
            List<int> legalBlocks =
                [
                    TileID.Stone,
                    TileID.Grass,
                    TileID.Dirt,
                    TileID.SnowBlock,
                    TileID.IceBlock,
                    TileID.ClayBlock,
                    TileID.Mud,
                    TileID.JungleGrass,
                    TileID.Sand,
                    TileID.Ash,
                    TileID.AshGrass
                ];

            bool canPlaceStatueHere = true;
            for (int i = 0; i < 3; i++) //check no obstructing blocks
                for (int j = 0; j < 4; j++)
                {
                    Tile tile = Framing.GetTileSafely(baseCheckX + i, baseCheckY + j);
                    if (WorldGen.SolidOrSlopedTile(tile))
                    {
                        canPlaceStatueHere = false;
                        break;
                    }
                }
            for (int i = 0; i < 3; i++) //check for solid foundation
            {
                Tile tile = Framing.GetTileSafely(baseCheckX + i, baseCheckY + 4);
                if (!WorldGen.SolidTile(tile) || !legalBlocks.Contains(tile.TileType))
                {
                    canPlaceStatueHere = false;
                    break;
                }
            }

            if (canPlaceStatueHere)
            {
                for (int i = 0; i < 3; i++) //MAKE SURE nothing in the way
                    for (int j = 0; j < 4; j++)
                        WorldGen.KillTile(baseCheckX + i, baseCheckY + j);

                WorldGen.PlaceTile(baseCheckX, baseCheckY + 4, TileID.GrayBrick, false, true);
                WorldGen.PlaceTile(baseCheckX + 1, baseCheckY + 4, TileID.GrayBrick, false, true);
                WorldGen.PlaceTile(baseCheckX + 2, baseCheckY + 4, TileID.GrayBrick, false, true);
                Tile tile = Main.tile[baseCheckX, baseCheckY + 4]; tile.Slope = 0;
                tile = Main.tile[baseCheckX + 1, baseCheckY + 4]; tile.Slope = 0;
                tile = Main.tile[baseCheckX + 2, baseCheckY + 4]; tile.Slope = 0;
                WorldGen.PlaceTile(baseCheckX + 1, baseCheckY + 3, ModContent.TileType<MutantStatueGiftTile>(), false, true);

                return true;
            }

            return false;
        }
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
            /*WorldGen.PlaceTile(Main.spawnTileX - 1, Main.spawnTileY, TileID.GrayBrick, false, true);
            WorldGen.PlaceTile(Main.spawnTileX, Main.spawnTileY, TileID.GrayBrick, false, true);
            WorldGen.PlaceTile(Main.spawnTileX + 1, Main.spawnTileY, TileID.GrayBrick, false, true);
            Main.tile[Main.spawnTileX - 1, Main.spawnTileY].slope(0);
            Main.tile[Main.spawnTileX, Main.spawnTileY].slope(0);
            Main.tile[Main.spawnTileX + 1, Main.spawnTileY].slope(0);
            WorldGen.PlaceTile(Main.spawnTileX, Main.spawnTileY - 1, ModContent.Find<ModTile>("Fargowiltas", "RegalStatueSheet"), false, true);*/

            TryPlacingUrns();

            int positionX = Main.spawnTileX - 1; //offset by dimensions of statue
            int positionY = Main.spawnTileY - 4;
            int checkUp = -30;
            int checkDown = 10;
            bool placed = false;
            for (int offsetX = -50; offsetX <= 50; offsetX++)
            {
                for (int offsetY = checkUp; offsetY <= checkDown; offsetY++)
                {
                    if (TryPlacingStatue(positionX + offsetX, positionY + offsetY))
                    {
                        placed = true;
                        WorldSavingSystem.PlacedMutantStatue = true;
                        break;
                    }
                }

                if (placed)
                    break;
            }

        }


        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int mushroomIndex = getStepIndex(tasks, "Mushroom Patches");
            tasks.Insert(mushroomIndex + 1, new PassLegacy("Bouncy Mushroom", addBouncyMushrooms));

            if (SquirrelWorkshopGenSystem.ShouldGenerate)
                tasks[getStepIndex(tasks, "Living Trees")] = new PassLegacy("Living Trees", delegate
                {
                    {
                        #region Yucky Vanilla Copypaste 1
                        int num = 200;
                        double num2 = Main.maxTilesX / 4200.0;
                        int num3 = WorldGen.genRand.Next(0, (int)(2.0 * num2) + 1);
                        if (num3 == 0 && WorldGen.genRand.Next(2) == 0)
                        {
                            num3++;
                        }
                        if (WorldGen.drunkWorldGen)
                        {
                            num3 += (int)(2.0 * num2);
                        }
                        else if (Main.tenthAnniversaryWorld)
                        {
                            num3 += (int)(3.0 * num2);
                        }
                        else if (WorldGen.remixWorldGen)
                        {
                            num3 += (int)(2.0 * num2);
                        }
                        #endregion Yucky Vanilla Copypaste 1
                        #region Living Wood Tree Pity
                        if (num3 == 0)
                        {
                            num3 = 1;
                        }
                        #endregion Living Wood Tree Pity
                        #region Yucky Vanilla Copypaste 2
                        for (int i = 0; i < num3; i++)
                        {
                            bool flag = false;
                            int num4 = 0;
                            while (!flag)
                            {
                                num4++;
                                if (num4 > Main.maxTilesX / 2)
                                {
                                    flag = true;
                                }
                                int num5 = WorldGen.genRand.Next(WorldGen.beachDistance, Main.maxTilesX - WorldGen.beachDistance);
                                if (WorldGen.tenthAnniversaryWorldGen && !WorldGen.remixWorldGen)
                                {
                                    num5 = WorldGen.genRand.Next((int)(Main.maxTilesX * 0.15), (int)(Main.maxTilesX * 0.85f));
                                }
                                if (num5 <= Main.maxTilesX / 2 - num || num5 >= Main.maxTilesX / 2 + num)
                                {
                                    int j;
                                    for (j = 0; !Main.tile[num5, j].HasTile && j < Main.worldSurface; j++)
                                    {
                                    }
                                    if (Main.tile[num5, j].TileType == TileID.Dirt)
                                    {
                                        j--;
                                        if (j > 150)
                                        {
                                            bool flag2 = true;
                                            for (int k = num5 - 50; k < num5 + 50; k++)
                                            {
                                                for (int l = j - 50; l < j + 50; l++)
                                                {
                                                    if (Main.tile[k, l].HasTile)
                                                    {
                                                        switch (Main.tile[k, l].TileType)
                                                        {
                                                            case TileID.BlueDungeonBrick:
                                                            case TileID.GreenDungeonBrick:
                                                            case TileID.PinkDungeonBrick:
                                                            case TileID.Cloud:
                                                            case TileID.RainCloud:
                                                            case TileID.SnowCloud:
                                                            case TileID.CrackedBlueDungeonBrick:
                                                            case TileID.CrackedGreenDungeonBrick:
                                                            case TileID.CrackedPinkDungeonBrick:
                                                                flag2 = false;
                                                                break;
                                                        }
                                                    }
                                                }
                                            }
                                            for (int m = 0; m < GenVars.numMCaves; m++)
                                            {
                                                if (num5 > GenVars.mCaveX[m] - 50 && num5 < GenVars.mCaveX[m] + 50)
                                                {
                                                    flag2 = false;
                                                    break;
                                                }
                                            }
                                            if (flag2)
                                            {
                                                flag = WorldGen.GrowLivingTree(num5, j);
                                                if (flag)
                                                {
                                                    for (int n = -1; n <= 1; n++)
                                                    {
                                                        if (n != 0)
                                                        {
                                                            int num6 = num5;
                                                            int num7 = WorldGen.genRand.Next(4);
                                                            if (WorldGen.drunkWorldGen || Main.tenthAnniversaryWorld)
                                                            {
                                                                num7 += WorldGen.genRand.Next(2, 5);
                                                            }
                                                            else if (WorldGen.remixWorldGen)
                                                            {
                                                                num7 += WorldGen.genRand.Next(1, 6);
                                                            }
                                                            for (int num8 = 0; num8 < num7; num8++)
                                                            {
                                                                num6 += WorldGen.genRand.Next(13, 31) * n;
                                                                if (num6 <= Main.maxTilesX / 2 - num || num6 >= Main.maxTilesX / 2 + num)
                                                                {
                                                                    int num9 = j;
                                                                    if (Main.tile[num6, num9].HasTile)
                                                                    {
                                                                        while (Main.tile[num6, num9].HasTile)
                                                                        {
                                                                            num9--;
                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        for (; !Main.tile[num6, num9].HasTile; num9++)
                                                                        {
                                                                        }
                                                                        num9--;
                                                                    }
                                                                    flag2 = true;
                                                                    for (int num10 = num5 - 50; num10 < num5 + 50; num10++)
                                                                    {
                                                                        for (int num11 = j - 50; num11 < j + 50; num11++)
                                                                        {
                                                                            if (Main.tile[num10, num11].HasTile)
                                                                            {
                                                                                switch (Main.tile[num10, num11].TileType)
                                                                                {
                                                                                    case TileID.BlueDungeonBrick:
                                                                                    case TileID.GreenDungeonBrick:
                                                                                    case TileID.PinkDungeonBrick:
                                                                                    case TileID.Cloud:
                                                                                    case TileID.RainCloud:
                                                                                    case TileID.SnowCloud:
                                                                                    case TileID.CrackedBlueDungeonBrick:
                                                                                    case TileID.CrackedGreenDungeonBrick:
                                                                                    case TileID.CrackedPinkDungeonBrick:
                                                                                        flag2 = false;
                                                                                        break;
                                                                                }
                                                                            }
                                                                        }
                                                                    }
                                                                    if (flag2)
                                                                    {
                                                                        WorldGen.GrowLivingTree(num6, num9, patch: true);
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        Main.tileSolid[192] = false;
                        #endregion Yucky Vanilla Copypaste 2
                    };
                });
        }

        private int getStepIndex(List<GenPass> tasks, string name)
        {
            return tasks.FindIndex(genPass => genPass.Name.Equals(name));
        }

        public void addWaterToUGDesert()
        {
            Rectangle undergroundDesertLocation = GenVars.UndergroundDesertLocation;
            int x15 = undergroundDesertLocation.Center.X;
            int j4 = undergroundDesertLocation.Top - 10;


            //if (GenVars.UndergroundDesertLocation.Contains(new Point(num936, num937)))


            //    WorldGen.Pyramid(x15, j4);
        }

        private void addBouncyMushrooms(GenerationProgress progress, GameConfiguration configuration)
        {
            for (int i = 0; i < GenVars.numMushroomBiomes; i++)
            {
                Point mushroomPoint = GenVars.mushroomBiomesPosition[i];

                //pick some random points close by the center point
                for (int j = 0; j < 10; j++)
                {
                    int x = WorldGen.genRand.Next(mushroomPoint.X - 50, mushroomPoint.X + 50);
                    int y = WorldGen.genRand.Next(mushroomPoint.Y - 50, mushroomPoint.Y + 50);

                    //try to move to an open surface
                    Tile tile;

                    do
                    {
                        tile = Main.tile[x, y--];

                    } while (tile.HasTile);

                    y += 2;

                    if (!Main.tile[x, y].HasTile)
                    {
                        continue;
                    }

                    //ore spot
                    if (WorldGen.genRand.NextBool())
                    {
                        int strength = WorldGen.genRand.Next(5, 15);
                        int steps = WorldGen.genRand.Next(5, 15);

                        WorldGen.OreRunner(x, y, strength, steps, (ushort)ModContent.TileType<BounshroomTile>());
                    }
                    else
                    {
                        int height = WorldGen.genRand.Next(2, 6);
                        int width = WorldGen.genRand.Next(3, 8);

                        createMarioMushroom(x, y, height, width);
                    }

                }




            }


        }

        private void createMarioMushroom(int x, int y, int height, int width)
        {
            if (width % 2 == 0)
            {
                width++;
            }

            y = y - height;

            //surface
            for (int i = x - width / 2; i <= x + width / 2; i++)
            {
                addBlock(i, y, ModContent.TileType<BounshroomTile>());
            }

            //stalk
            for (int i = y; i < y + height; i++)
            {
                addBlock(x, i, ModContent.TileType<BounshroomTile>());
            }
        }

        private void addBlock(int x, int y, int type)
        {
            WorldGen.PlaceTile(x, y, type, mute: true, forced: true);

            //Main.tile[x, y].TileType = (ushort)type;
            //Main.tile[x, y].ClearBlockPaintAndCoating();
            //WorldGen.SquareTileFrame(x, y);

            //if (Main.netMode == 2)
            //{
            //    NetMessage.SendTileSquare(-1, x, y);
            //}
        }
    }
}
