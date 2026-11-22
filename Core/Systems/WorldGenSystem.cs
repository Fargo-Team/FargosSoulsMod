using FargowiltasSouls.Content.Bosses.CursedCoffin.SummoningMethod;
using FargowiltasSouls.Content.Items.Placables.FramedTiles;
using FargowiltasSouls.Content.Items.Placables.Furniture;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace FargowiltasSouls.Core.Systems
{
    public class WorldGenSystem : ModSystem
    {
        public static bool ToggleWaterChestBait;
        public static void AddBaitToWaterChests(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = Language.GetTextValue("Mods.FargowiltasSouls.UI.ChestLootChangesGen");
            int count = 0;
            for (int i = 0; i < Main.maxChests; i++)
            {
                Chest chest = Main.chest[i];
                if (chest == null)
                {
                    continue;
                }
                Tile chestTile = Main.tile[chest.x, chest.y]; // Water Chest frameX
                if (chestTile.TileType == TileID.Containers && chestTile.TileFrameX / 36 == 17)
                {
                    for (int j = 0; j < Chest.maxItems; j++)
                    {
                        Item item = chest.item[j];
                        if (item.IsAir)
                        {
                            int stack = WorldGen.genRand.Next(2, 5);
                            item.SetDefaults(ItemID.ApprenticeBait);
                            item.stack = stack;
                            count += stack;
                            break;
                        }
                    }
                }
            }
            if (count > 0)
                FargowiltasSouls.Instance.Logger.Info($"Added {count} Apprentice Bait to various Water Chests");
        }
        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int mushroomIndex = getStepIndex(tasks, "Shinies");
            tasks.Insert(mushroomIndex + 1, new PassLegacy("Bouncy Mushroom", addBouncyMushrooms));
            if (ToggleWaterChestBait)
            {
                int waterChestIndex = getStepIndex(tasks, "Water Chests");
                tasks.Insert(waterChestIndex + 1, new PassLegacy("Modifying Chest Loot", AddBaitToWaterChests));
            }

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
        }

        private void addBouncyMushrooms(GenerationProgress progress, GameConfiguration configuration)
        {
            for (int i = 0; i < GenVars.numMushroomBiomes; i++)
            {
                Point mushroomPoint = GenVars.mushroomBiomesPosition[i];

                List<Vector2> spawnlist = new List<Vector2>();
                spawnlist.Add(new(0, 0));


                //pick some random points close by the center point
                for (int j = 0; j < 30; j++)
                {
                    int x = WorldGen.genRand.Next(mushroomPoint.X - 50, mushroomPoint.X + 50);
                    int y = WorldGen.genRand.Next(mushroomPoint.Y - 50, mushroomPoint.Y + 50);
                    bool valid = false;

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


                    foreach (Vector2 v in spawnlist) //basically just check if theres anything else close by. is this scuffed?
                    {
                        Vector2 testLocation = new(x, y);
                        if (spawnlist.All(v => v.DistanceSQ(testLocation) > 35))
                        {
                            spawnlist.Add(testLocation);
                            valid = true;
                            break;
                        }
                    }
                    if (!valid) continue;

                    int height = WorldGen.genRand.Next(5, 12);
                    int width = WorldGen.genRand.Next(5, 8);
                    if (WorldGen.genRand.NextBool() && !Main.tile[x, y - height - 1].HasTile)
                    {
                        createMarioMushroom(x, y, height, width);
                    }
                    else if (WorldGen.genRand.NextBool() && !Main.tile[x, y - 2].HasTile)
                    {
                        WorldGen.PlaceTile(x, y - 1, ModContent.TileType<BigBounshroomTile>(), false, true);
                    }
                    else
                    {
                        createMushroomPlatform(x, y, width);
                    }

                }
            }


        }

        private void createMushroomPlatform(int x, int y, int width)
        {
            for (int i = x - width / 2; i <= x + width / 2; i++)
            {
                addBlock(i, y, ModContent.TileType<BounshroomTile>());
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
            //second layer, random
            if (WorldGen.genRand.NextBool())
            {
                for (int i = (x - width / 2) + 1; i <= (x + width / 2) - 1; i++)
                {
                    addBlock(i, y - 1, ModContent.TileType<BounshroomTile>());
                }
            }

            //stalk
            for (int i = y + 1; i < y + height; i++)
            {
                addBlock(x, i, TileID.MushroomBeam);
            }
        }

        private void addBlock(int x, int y, int type)
        {
            WorldGen.PlaceTile(x, y, type, mute: true, forced: true);
        }
    }
}
