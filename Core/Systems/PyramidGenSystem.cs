using Fargowiltas;
using FargowiltasSouls.Content.Items.Placables;
using FargowiltasSouls.Content.Items.Placables.Furniture.Paintings;
using FargowiltasSouls.Content.WorldGeneration;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace FargowiltasSouls.Core.Systems
{
    public class PyramidGenSystem : ModSystem
    {
        public static bool ShouldGenerateArena => FargowiltasSouls.RemnantsMod == null;

        public static List<string> PassesToWaitFor { get; } = ["SOTS: Pyramid"];

        public static bool ShouldWaitForPasses { get; private set; }

        public override void Load()
        {
            On_WorldGen.Pyramid += OnPyramidGen;
            On_WorldGen.PlaceTile += OnPlaceTile;
            On_WorldGen.CanKillTile_int_int_refBoolean += OnCanKillTile;
            On_Player.PickWall += OnPickWall;
            On_WorldGen.KillWall += OnKillWall;
        }
        public override void Unload()
        {
            On_WorldGen.Pyramid -= OnPyramidGen;
            On_WorldGen.PlaceTile -= OnPlaceTile;
            On_WorldGen.CanKillTile_int_int_refBoolean -= OnCanKillTile;
        }
        public static Point PyramidLocation = new(); // Doesn't save. Only used within worldgen.
        public override void PreWorldGen()
        {
            PyramidLocation = new();
        }
        public static bool OnPyramidGen(On_WorldGen.orig_Pyramid orig, int i, int j)
        {
            bool ret = orig(i, j);
            if (ret && ShouldGenerateArena && !ShouldWaitForPasses)
            {
                if (PyramidLocation == Point.Zero)
                {
                    PyramidLocation = new(i, j);
                }
            }
            return ret;
        }
        public static bool OnPlaceTile(On_WorldGen.orig_PlaceTile orig, int i, int j, int Type, bool mute = false, bool forced = false, int plr = -1, int style = 0)
        {
            if (!TileID.Sets.Torch[Type] && CoffinProtectionActive(i, j))
                return false;
            return orig(i, j, Type, mute, forced, plr, style);
        }
        public static bool OnCanKillTile(On_WorldGen.orig_CanKillTile_int_int_refBoolean orig, int x, int y, out bool blockDamaged)
        {
            bool ret = orig(x, y, out blockDamaged);
            if (FargoGlobalTile.SolidTile(x, y) && CoffinProtectionActive(x, y))
                ret = false;
            return ret;
        }
        public static void OnPickWall(On_Player.orig_PickWall orig, Player player, int x, int y, int damage)
        {
            if (CoffinProtectionActive(x, y))
                return;
            orig(player, x, y, damage);
        }
        public static void OnKillWall(On_WorldGen.orig_KillWall orig, int i, int j, bool fail = false)
        {
            if (CoffinProtectionActive(i, j))
                return;
            orig(i, j, fail);
        }
        // Tile protection with this is done in FargoGlobalTile.
        public static bool CoffinProtectionActive(int x, int y) => !WorldGen.generatingWorld && !WorldSavingSystem.DownedBoss[(int)WorldSavingSystem.Downed.CursedCoffin] && CoffinArena.PaddedRectangle.Contains(x, y);
        public static bool ArenaItemPrevention(Item item, Player player)
        {
            bool illegalItem = false;
            bool buildItem = false;

            // no placing
            if (!ItemID.Sets.Torches[item.type] && (item.createTile != -1 || item.createWall != -1))
            {
                illegalItem = true;
                buildItem = true;
            }

            // no mining
            if (item.pick != 0 || item.hammer != 0 || item.axe != 0)
                illegalItem = true;

            if (item.type == ItemID.WetBomb || item.type == ItemID.LavaBomb)
            {
                illegalItem = true;
                buildItem = true;
            }

            if (!illegalItem)
                return false;

            Point tilePos = Main.MouseWorld.ToTileCoordinates();
            if ((FargoGlobalTile.SolidTile(tilePos.X, tilePos.Y) || buildItem) && CoffinProtectionActive(tilePos.X, tilePos.Y))
                return true;

            return false;
        }
        public override void PreUpdateWorld()
        {
            //Main.NewText("pyramid pos: " + PyramidLocation.X + " " + PyramidLocation.Y + " your pos: " + Main.LocalPlayer.Bottom.ToTileCoordinates().X + " " + Main.LocalPlayer.Bottom.ToTileCoordinates().Y);
        }
        // Rummages through the world until it finds a valid spot for a Pyramid
        // Runs the "generate dune + designate pyramid" code except without generating a dune, until a pyramid spot is found in Sand tiles
        public static void DesignatePyramidSpot()
        {
            double worldSizeXMod = (double)Main.maxTilesX / 4200.0;
            //DunesBiome dunesBiome = GenVars.configuration.CreateBiome<DunesBiome>();
            int safety = 0;
            while (++safety < 10000)
            {
                Point dunePoint = Point.Zero;
                bool validated = false;
                int huh = 0; // what's up with this variable. it's very strange.
                while (!validated)
                {
                    dunePoint = WorldGen.RandomWorldPoint(0, 500, 0, 500);
                    bool nearJungle = Math.Abs(dunePoint.X - GenVars.jungleOriginX) < (int)(600.0 * worldSizeXMod);
                    bool nearEdge = Math.Abs(dunePoint.X - Main.maxTilesX / 2) < 300;
                    bool nearSnow = dunePoint.X > GenVars.snowOriginLeft - 300 && dunePoint.X < GenVars.snowOriginRight + 300;
                    huh++;
                    if (huh >= Main.maxTilesX)
                    {
                        nearJungle = false;
                    }
                    if (huh >= Main.maxTilesX * 2)
                    {
                        nearSnow = false;
                    }
                    validated = !(nearJungle || nearEdge || nearSnow);
                }
                //dunesBiome.Place(dunePoint, GenVars.structures);
                int x = WorldGen.genRand.Next(dunePoint.X - 200, dunePoint.X + 200);
                for (int y = 0; y < Main.maxTilesY; y++)
                {
                    if (WorldGen.InWorld(x, y, 30) && Main.tile[x, y].HasTile && Main.tile[x, y].TileType == TileID.Sand)
                    {
                        if (GenVars.numPyr < 0)
                            GenVars.numPyr = 0;
                        GenVars.PyrX[GenVars.numPyr] = x;
                        GenVars.PyrY[GenVars.numPyr] = y + 20;
                        GenVars.numPyr++;
                        return;
                    }
                }
            }
        }
        // Validates a pyramid position. Index is used to be consistent with vanilla code for doing this.
        public static bool ValidatePosition(int x, int y, int index)
        {
            // Checks built into Pyramids pass.

            if (
                x <= 300
             || x >= Main.maxTilesX - 300
             || (GenVars.dungeonSide < 0 && x < GenVars.dungeonX + Main.maxTilesX * 0.15)
             || (GenVars.dungeonSide > 0 && x > GenVars.dungeonX - Main.maxTilesX * 0.15)
            )
            {
                return false;
            }

            for (; !Main.tile[x, y].HasTile && y < Main.worldSurface; y++)
            {
            }

            if (y >= Main.worldSurface || Main.tile[x, y].TileType != TileID.Sand)
            {
                return false;
            }

            int horizontalDistanceToClosestPyramid = Main.maxTilesX;
            for (int i = 0; i < index; i++)
            {
                int distanceToThisPyramid = Math.Abs(x - GenVars.PyrX[i]);
                if (distanceToThisPyramid < horizontalDistanceToClosestPyramid)
                {
                    horizontalDistanceToClosestPyramid = distanceToThisPyramid;
                }
            }
            int minDistanceToAnotherPyramid = 220;
            if (WorldGen.drunkWorldGen)
            {
                minDistanceToAnotherPyramid /= 2;
            }

            if (horizontalDistanceToClosestPyramid < minDistanceToAnotherPyramid)
            {
                return false;
            }

            y--;

            // Checks built into WorldGen::Pyramid

            if (Main.tile[x, y].TileType == TileID.SandstoneBrick || Main.tile[x, y].WallType == WallID.PalmWood)
            {
                return false;
            }

            return true;
        }
        public bool SaveDrunkWorldGen;
        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            if (!ShouldGenerateArena)
                return;

            ShouldWaitForPasses = tasks.Any(x => PassesToWaitFor.Contains(x.Name));

            // Find index of Pyramid pass

            // Find latest pass after pyramid generation.
            int pyramidIndex = tasks.FindIndex(p => p.Name.Equals("Pyramids"));
            // Before Pyramid pass, if there's STILL no valid pyramid spot, keep designating Pyramid spots until one works.
            tasks.Insert(pyramidIndex, new PassLegacy("GuaranteePyramidAgain", delegate
            {
                if (ShouldWaitForPasses)
                {
                    // Don't force a pyramid normally if we have to wait.
                    return;
                }

                // Attempt to ensure there is an allegedly "valid" location.
                bool anyValidPyramid = false;
                int safety = 0;
                while (!anyValidPyramid && ++safety < 1000)
                {
                    for (int pyrIndex = 0; pyrIndex < GenVars.numPyr; pyrIndex++)
                    {
                        anyValidPyramid |= ValidatePosition(GenVars.PyrX[pyrIndex], GenVars.PyrY[pyrIndex], pyrIndex);
                    }

                    if (!anyValidPyramid)
                    {
                        // Just keep doing it until it works
                        GenVars.numPyr--; // Decrement to never hit the array index limit. Overwriting older pyramid spots is fine since this only runs if none are valid anyway.
                        DesignatePyramidSpot();
                    }
                }
            }));

            //The Pyramids pass index has incremented, so increment index tracker
            // Force it to run after any other waiting passes.
            pyramidIndex = PassesToWaitFor.Select(x => tasks.FindIndex(p => p.Name.Equals(x))).Append(pyramidIndex + 1).Max();
            // Generate Cursed Coffin arena right after Pyramid pass
            tasks.Insert(pyramidIndex + 1, new PassLegacy("CursedCoffinArena", (progress, config) =>
            {
                progress.Message = Language.GetTextValue("Mods.FargowiltasSouls.Message.WorldGen.Pyramid");
                ShouldWaitForPasses = false;
                if (PyramidLocation == Point.Zero)
                {
                    // In the event that there were no valid pyramids generated,
                    // attempt to force one.

                    // Generate at entrace.
                    Rectangle undergroundDesertLocation = GenVars.UndergroundDesertLocation;
                    int x = undergroundDesertLocation.Center.X;
                    int y = undergroundDesertLocation.Top - 10;
                    var didGenerate = WorldGen.Pyramid(x, y);

                    // Okay, desperate attempt to generate to the side.
                    if (!didGenerate)
                    {
                        var bounds = undergroundDesertLocation.Width - undergroundDesertLocation.Center.X;

                        for (var offset = 1; offset < bounds && !didGenerate; offset++)
                        {
                            didGenerate |= WorldGen.Pyramid(x + offset, y) || WorldGen.Pyramid(x - offset, y);
                        }
                    }
                }
                if (PyramidLocation != Point.Zero)
                {
                    CoffinArena.Generate(PyramidLocation);
                }
            }));

            int potsIndex = tasks.FindIndex(x => x.Name == "Pots");
            tasks.Insert(potsIndex + 1, new PassLegacy("CursedCoffinArenaCleanup", (progress, config) =>
            {
                if (WorldSavingSystem.CoffinArenaCenter != Point.Zero)
                {
                    int[] allowedTiles = [TileID.SandStoneSlab, TileID.SmoothSandstone, TileID.SandstoneBrick, TileID.GoldBrick, TileID.SandstoneColumn, TileID.Banners, ModContent.TileType<CoffinPaintingTile>(), TileID.LargePiles, TileID.LargePiles2, TileID.SmallPiles, TileID.Pots];

                    // doesnt quite include where the intended platforms of the structure are
                    //because desert houses use the same platforms would be annoying to determine which should stay and which should clear
                    Point topLeft = WorldSavingSystem.CoffinArenaCenter - new Point(29, 7);
                    Point bottomRight = WorldSavingSystem.CoffinArenaCenter + new Point(30, 17);
                    for (int i = topLeft.X; i <= bottomRight.X; i++)
                    {
                        for (int j = topLeft.Y; j <= bottomRight.Y; j++)
                        {
                            Tile tile = Main.tile[i, j];
                            if (!allowedTiles.Contains(tile.type))//clear any bullshit in the way
                            {
                                WorldGen.KillTile(i, j, noItem: true);
                            }
                            
                            if (j == bottomRight.Y)//ensure no holes in floor
                            {
                                WorldGen.PlaceTile(i, j, TileID.SandStoneSlab);
                            }
                        }
                    }
                    //bigger search area for pot conversion because they can spawn in the hallway leading up and on platforms in the ceiling
                    for (int i = topLeft.X - 14; i <= bottomRight.X+14; i++)
                    {
                        for (int j = topLeft.Y-10; j <= bottomRight.Y-1; j++)
                        {
                            Tile tile = Main.tile[i, j];
                            if (tile.type == TileID.Pots && tile.TileFrameY < 898)//start of desert pots
                            {
                                // convert to desert pot
                                Point16 t = FargoUtils.GetTopLeftTileInMultitile(i, j) + new Point16(0,1);
                                WorldGen.KillTile(t.X, t.Y, noItem:true); WorldGen.KillTile(t.X+1, t.Y, noItem: true); WorldGen.KillTile(t.X, t.Y-1, noItem: true); WorldGen.KillTile(t.X+1, t.Y-1, noItem: true);
                                WorldGen.PlacePot(t.X, t.Y, 28, Main.rand.Next(25, 28));
                            }
                        }
                    }

                }
            }));

        }
    }
}
