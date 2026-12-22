using FargowiltasSouls.Content.Items.Armor.Squirrel;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Items.Placables.Furniture.LivingWoodPlanks;
using FargowiltasSouls.Content.SquirrelWorkshop.Items;
using FargowiltasSouls.Content.SquirrelWorkshop.Tiles;
using Microsoft.CodeAnalysis;
using StructureHelper.API;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.WorldBuilding;
using static Daybreak.Common.Mathematics.Angle;

namespace FargowiltasSouls.Content.SquirrelWorkshop
{
    public class SquirrelWorkshopGenSystem : ModSystem
    {
        public override void SetStaticDefaults()
        {
            AllowedTiles = (bool[])TileID.Sets.GeneralPlacementTiles.Clone();
            AllowedTiles[TileID.Sandstone] = false;
            AllowedTiles[TileID.HardenedSand] = false;
            AllowedTiles[TileID.MushroomGrass] = true;
            AllowedTiles[TileID.Mud] = true;
            AllowedTiles[TileID.SandstoneBrick] = true;
        }

        public static bool ShouldGenerate = true;
        public static bool GeneratedWorkshop = false;
        public static bool ValidPosition = false;
        internal static List<Rectangle> _rooms = [];
        internal static List<CachedRoom> cachedRooms;
        internal static List<CachedChasm> cachedChasms;
        internal static List<CachedConnection> cachedConnections;
        public static List<Rectangle> SquirrelWorkshopRooms = [];

        public static Rectangle FinalRoomRectangle;
        public override void ClearWorld()
        {
            SquirrelWorkshopRooms = [];
            FinalRoomRectangle = Rectangle.Empty;


        }
        public override void SaveWorldData(TagCompound tag)
        {
            tag["SquirrelWorkshopRooms"] = SquirrelWorkshopRooms;
            tag["SquirrelWorkshopFinalRoom"] = FinalRoomRectangle;
        }
        public override void LoadWorldData(TagCompound tag)
        {
            SquirrelWorkshopRooms = [];
            if (tag.TryGet("SquirrelWorkshopRooms", out List<Rectangle> list))
                SquirrelWorkshopRooms = list;

            FinalRoomRectangle = Rectangle.Empty;
            if (tag.TryGet("SquirrelWorkshopFinalRoom", out Rectangle rect))
                FinalRoomRectangle = rect;
        }

        public override void PreWorldGen()
        {
            GeneratedWorkshop = false;
        }

        public override void PostUpdateEverything()
        {
            base.PostUpdateEverything();

            if (Main.mouseLeft && Main.mouseLeftRelease)
            {
                //Main.NewText(count);
                //GenerateWorkshop(Main.MouseWorld.ToTileCoordinates().X, Main.MouseWorld.ToTileCoordinates().Y);
                //Main.NewText(count);
            }

        }
        public static bool[] AllowedTiles = [];
        private int getStepIndex(List<GenPass> tasks, string name) // lazily copied from bobw
        {
            return tasks.FindIndex(genPass => genPass.Name.Equals(name));
        }
        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            tasks.Insert(getStepIndex(tasks, "Micro Biomes") + 1, new PassLegacy("Squirrel Workshop", SquirrelWorkshop));
        }
        public static void SquirrelWorkshop(GenerationProgress progress, GameConfiguration configuration)
        {
            if (!ShouldGenerate)
                return;
            progress.Message = Language.GetTextValue("Mods.FargowiltasSouls.UI.SquirrelWorkshopGen");

            string path = "Content/SquirrelWorkshop/";
            Mod mod = FargowiltasSouls.Instance;

            int attempts = 150000;

            for (int attempt = 0; attempt < attempts; attempt++)
            {
                int deadzone = 100;

                int x = WorldGen.genRand.NextBool() ? WorldGen.genRand.Next(Main.maxTilesX / 2 - deadzone * 10, Main.maxTilesX / 2 - deadzone) : WorldGen.genRand.Next(Main.maxTilesX / 2 + deadzone, Main.maxTilesX / 2 + deadzone * 10);
                if (x < 200 || x > Main.maxTilesX - 200)
                    continue;
                // avoid desert
                int desertLeft = GenVars.UndergroundDesertLocation.X;
                int desertRight = GenVars.UndergroundDesertLocation.Right;
                if (x > desertLeft - 120 && x < desertRight + 120)
                    continue;
                int checkHeight = 100;
                int y = WorldGen.genRand.Next((int)GenVars.worldSurface - checkHeight, (int)GenVars.worldSurface + checkHeight);

                Point origin = new(x, y);
                if (GenerateWorkshop(origin.X, origin.Y, true))
                {
                    GeneratedWorkshop = true;
                    break;
                }
            }

            if (!GeneratedWorkshop)
            {
                for (int attempt = 0; attempt < attempts; attempt++)
                {
                    int deadzone = 400;

                    int x = GenVars.dungeonSide > 0 ? WorldGen.genRand.Next(200, Main.maxTilesX / 2 - deadzone) : WorldGen.genRand.Next(Main.maxTilesX / 2 + deadzone, Main.maxTilesX - 200);
                    if (x < 200 || x > Main.maxTilesX - 200)
                        continue;
                    // avoid desert
                    int desertLeft = GenVars.UndergroundDesertLocation.X;
                    int desertRight = GenVars.UndergroundDesertLocation.Right;
                    if (x > desertLeft - 120 && x < desertRight + 120)
                        continue;
                    int checkHeight = 40;
                    int y = WorldGen.genRand.Next((int)GenVars.worldSurface - checkHeight, (int)GenVars.worldSurface + checkHeight);

                    Point origin = new(x, y);
                    if (GenerateWorkshop(origin.X, origin.Y))
                    {
                        GeneratedWorkshop = true;
                        break;
                    }
                }
            }
        }
        public static float MaxHeight;
        public static void GenerateRoom(string path, Point16 pos, Rectangle rect)
        {
            cachedRooms.Add(new(pos, path, rect));
        }
        public static bool GenerateWorkshop(int i, int j, bool lenient = false)
        {
            ValidPosition = true;
            cachedRooms = [];
            cachedChasms = [];
            cachedConnections = [];

            string path = "Content/SquirrelWorkshop/";
            Mod mod = FargowiltasSouls.Instance;

            string pathEntrance = path + "Entrance1";
            var size = StructureHelper.API.Generator.GetStructureDimensions(pathEntrance, mod);
            Point origin = new(i, j);

            int sizeX = size.X;
            int sizeY = size.Y;

            Point left = origin;
            Point right = origin;
            left.X -= sizeX / 2;
            right.X += sizeX / 2;

            // initial check
            if (!WorldGen.InWorld(left.X, left.Y, 8) || !WorldGen.InWorld(right.X, right.Y, 8))
                return false;

            // find ground on both corners; if both match, continue
            left = FargoSoulsUtil.FindGround(left);
            right = FargoSoulsUtil.FindGround(right);

            if (!WorldGen.InWorld(left.X, left.Y, 8) || !WorldGen.InWorld(right.X, right.Y, 8))
                return false;

            if (Math.Abs(left.Y - right.Y) > 20)
                return false;

            if (Main.tile[left.X, left.Y + 1].TileType is not TileID.Dirt or TileID.Grass || Main.tile[right.X, right.Y + 1].TileType is not TileID.Dirt or TileID.Grass)
                return false;

            // collision near top of tree? then something is wrong
            if (Collision.SolidCollision(left.ToWorldCoordinates() - Vector2.UnitY * 16 * (sizeY + 5), sizeX * 16, 16 * 10))
                return false;

            float y = MathF.Min(left.Y, right.Y);
            for (int step = 0; step < sizeX; step++)
            {
                Point stepPos = left;
                stepPos.X += step;
                stepPos = FargoSoulsUtil.FindGround(stepPos);
                y = MathF.Min(left.Y, stepPos.Y);
            }


            Point16 pos = new(i, (int)y);

            // ENTRANCE
            // normalize pos to be the center of the structure at ground level
            Point16 entrancePos = new(pos.X - size.X / 2, pos.Y - size.Y * 4 / 5);
            Rectangle rect = new(entrancePos.X, entrancePos.Y, size.X, size.Y);
            int extendX = lenient ? 20 : 50;
            int extendY = lenient ? 20 : 60;
            Rectangle rectExtended = new(entrancePos.X - extendX, entrancePos.Y, size.X + extendX * 2, size.Y + extendY);
            // other basic checks
            if (GenVars.structures != null && !GenVars.structures.CanPlaceFixed(rectExtended, AllowedTiles, 2))
                return false;

            GenerateRoom(pathEntrance, entrancePos, rect);

            int chasm = WorldGen.genRand.Next(60, 80);

            int minChasm = (int)(GenVars.worldSurfaceHigh + 25);
            if (entrancePos.Y + size.Y + chasm < minChasm)
                chasm = minChasm - size.Y - entrancePos.Y;

            int nextSwitch = WorldGen.genRand.Next(6, 10);

            MaxHeight = entrancePos.Y + size.Y + 30;
            MaxHeight = MathF.Max(MaxHeight, (float)GenVars.worldSurfaceHigh + 10);

            List<Point> chasmPoints = [];

            for (int chasmY = 0; chasmY < chasm; chasmY++)
            {
                nextSwitch--;
                if (nextSwitch <= 0)
                {
                    pos = new(pos.X + (WorldGen.genRand.NextBool() ? 1 : -1), pos.Y);
                    nextSwitch = WorldGen.genRand.Next(6, 10);
                }
                chasmPoints.Add(new(pos.X, entrancePos.Y + size.Y + chasmY));
                

            }

            Rectangle chasmRect = new(pos.X - 2, entrancePos.Y + size.Y + 2, 4, chasm - 4);
            cachedChasms.Add(new(chasmPoints, chasmRect));

            // ENTRANCE HUB
            string pathHub = path + "EntranceHub1";
            Point16 hubPos = new(pos.X, entrancePos.Y + size.Y + chasm); // bottom of entrance blueprint + chasm
            size = StructureHelper.API.Generator.GetStructureDimensions(pathHub, mod);
            hubPos = new(hubPos.X - size.X / 2, hubPos.Y);

            rect = new(hubPos.X, hubPos.Y, size.X, size.Y);
            GenerateRoom(pathHub, hubPos, rect);

            // GET DIRECTION DICT

            string roomsDirectory = "Content/SquirrelWorkshop/Rooms";
            string[] tempRoomPaths = FargowiltasSouls.Instance.GetFileNames().Where(x => x.StartsWith(roomsDirectory + "/") && x.EndsWith(".shstruct")).ToArray();
            for (int z = 0; z < tempRoomPaths.Length; z++)
            {
                tempRoomPaths[z] = tempRoomPaths[z].Replace(".shstruct", "");
            }

            if (!WorldGen.genRand.NextBool(10))
            {
                var roomList = tempRoomPaths.ToList();
                roomList.RemoveAll(i => i.Contains("ForgottenTree"));
                tempRoomPaths = [.. roomList];
            }

            var dict = GetStructureEntrances(tempRoomPaths);

            // start at left entrance and go
            _rooms = [];
            count = 0;
            roomPaths = tempRoomPaths; //[roomsDirectory + "/Squirrel_Workshop_fightLRUD", roomsDirectory + "/Squirrel_Workshop_FightLR"];
            roomEntrances = dict;
            GenerateFromCore(new(hubPos.X, hubPos.Y), new(size.X, size.Y));
            
            return ValidPosition;
        }

        public static int[] PrimaryLoot =>
        [
            ModContent.ItemType<AcornHammer>(),
            ModContent.ItemType<Sparkthrower>(),
            ModContent.ItemType<RazorleafStaff>(),
            ModContent.ItemType<TailWhip>(),
            ModContent.ItemType<LivingWoodLure>(),
            ModContent.ItemType<WoodlandCharm>(),
        ];
        public static int[] SecondaryLoot =>
        [
            ModContent.ItemType<SquirrelPawcart>(),
            ModContent.ItemType<SquirrelFurCap>(),
            ItemID.Aglet,
            //ItemID.Radar,
        ];
        public static List<(int, int)> GetChestLoot(int primaryItemIndex, int secondaryItemIndex, bool worldGen = true)
        {
            var itemsToAdd = new List<(int type, int stack)>();

            // main item
            int primaryIndex = primaryItemIndex;
            primaryIndex %= PrimaryLoot.Length;

            int secondaryIndex = secondaryItemIndex;
            secondaryItemIndex %= SecondaryLoot.Length;
            // surface chest loot + new loot
            int primaryItem = PrimaryLoot[primaryIndex];
            int secondaryItem = SecondaryLoot[secondaryIndex];

            itemsToAdd.Add((primaryItem, 1));
            if (worldGen ? WorldGen.genRand.NextBool(3) : Main.rand.NextBool(3))
                itemsToAdd.Add((secondaryItem, 1));

            int pulls = 3;
            var indices = worldGen ?
                Enumerable.Range(0, 6).OrderBy(_ => WorldGen.genRand.Next()).Take(pulls).ToList() :
                Enumerable.Range(0, 6).OrderBy(_ => Main.rand.Next()).Take(pulls).ToList();

            for (int j = 0; j < indices.Count; j++)
            {
                switch (indices[j])
                {
                    case 0: // random fruit
                        int fruit = Main.rand.NextFromCollection([ItemID.Apple, ItemID.Apricot, ItemID.Grapefruit, ItemID.Lemon, ItemID.Peach]);
                        itemsToAdd.Add((fruit, Main.rand.Next(1, 3)));
                        break;
                    case 1: // random potion
                        int pot = Main.rand.NextFromCollection([ItemID.RegenerationPotion, ItemID.SwiftnessPotion, ItemID.IronskinPotion, ItemID.ShinePotion, ItemID.NightOwlPotion, ItemID.MiningPotion, ItemID.BuilderPotion]);
                        itemsToAdd.Add((pot, Main.rand.Next(1, 3)));
                        break;
                    case 2: // random material. 50/50 planks or acorn
                        int planks = ModContent.ItemType<Planks>();
                        int acorns = Main.rand.NextFromCollection(
                        [
                        ItemID.Acorn,
                        ItemID.GemTreeAmberSeed,
                        ItemID.GemTreeAmethystSeed,
                        ItemID.GemTreeDiamondSeed,
                        ItemID.GemTreeEmeraldSeed,
                        ItemID.GemTreeRubySeed,
                        ItemID.GemTreeSapphireSeed,
                        ItemID.GemTreeTopazSeed
                        ]);
                        itemsToAdd.Add(Main.rand.NextBool() ? (planks, Main.rand.Next(8, 12)) : (acorns, Main.rand.Next(3, 6)));
                        break;
                    case 3: // healing pot
                        itemsToAdd.Add((ItemID.LesserHealingPotion, Main.rand.Next(3, 6)));
                        break;
                    case 4: // misc
                        int misc1 = Main.rand.NextFromCollection([ItemID.Rope, ItemID.Torch, ItemID.Bottle]);
                        itemsToAdd.Add((misc1, Main.rand.Next(10, 31)));
                        break;
                    case 5: // money
                        itemsToAdd.Add((ItemID.SilverCoin, Main.rand.Next(5, 21)));
                        break;
                }
            }

            return itemsToAdd;
        }
        public static void GenerateFromCore(Point topLeft, Point size)
        {

            List<(Point Position, EntranceDirection Direction, string PreviousRoom)> startLocations = [];
            startLocations.Add(new(new(topLeft.X, topLeft.Y + 24), EntranceDirection.Left, ""));
            startLocations.Add(new(new(topLeft.X + size.X - 1, topLeft.Y + 28), EntranceDirection.Right, ""));
            startLocations.Add(new(new(topLeft.X + size.X / 2 - 1, topLeft.Y + size.Y - 1), EntranceDirection.Down, ""));

            count = 0;

            List<(Point Position, EntranceDirection Direction, string PreviousRoom)> leftoverExits = [];
            List<(Point Position, EntranceDirection Direction, string PreviousRoom)> deadEndExits = [];

            if (startLocations.Count <= 0)
                return;

            var pathStart = PickPathExit(startLocations, 0);
            foreach (var location in startLocations)
            {
                if (location.Position != pathStart.Position || location.Direction != pathStart.Direction)
                    leftoverExits.Add(location);
            }

            bool succeed = GeneratePathToFinalRoom(pathStart.Position, pathStart.Direction, 10, 0, "", leftoverExits, deadEndExits);
            if (!succeed)
                ValidPosition = false;
            if (!ValidPosition)
                return;

            List<(Point Position, EntranceDirection Direction, string PreviousRoom)> connectorExits = [.. leftoverExits];
            foreach (var location in connectorExits)
            {
                if (TryGenerateConnectorRoom(location.Position, location.Direction, location.PreviousRoom, out string roomPath, out Point16 roomPos, out Entrance usedEntrance, 0, deadEndExits))
                {
                    AddUnusedExits(deadEndExits, roomPath, roomPos, Opposite(location.Direction), usedEntrance, null);
                }
                else
                {
                    deadEndExits.Add(location);
                }
            }

            foreach (var location in deadEndExits)
            {
                TryGenerateDeadEnd(location.Position, location.Direction, location.PreviousRoom);
            }

            // ACTUALLY GENERATE

            if (!ValidPosition)
                return;

            foreach (var room in cachedRooms)
                room.Generate();
            foreach (var chasm in cachedChasms)
                chasm.Generate();
            foreach (var connection in cachedConnections)
                connection.Generate();

            // don't need to keep this data
            cachedRooms = [];
            cachedChasms = [];
            cachedConnections = [];

            var rooms = new List<Rectangle>(_rooms);
            rooms = rooms.OrderBy(_ => WorldGen.genRand.NextBool()).ToList();

            int chests = 12;
            int specialItems = PrimaryLoot.Length;
            int secondaryItems = SecondaryLoot.Length;
            var specialIndices = Enumerable.Range(0, chests + 1).OrderBy(_ => WorldGen.genRand.Next()).ToList();
            var secondaryIndices = Enumerable.Range(0, chests + 1).OrderBy(_ => WorldGen.genRand.Next()).ToList();
            for (int j = 0; j < specialIndices.Count; j++)
            {
                specialIndices[j] %= specialItems;
            }
            for (int s = 0; s < secondaryIndices.Count; s++)
            {
                secondaryIndices[s] %= secondaryItems;
            }

            void PopulateChest(int chestIndex, Chest? chest)
            {
                var itemsToAdd = GetChestLoot(specialIndices[chestIndex], secondaryIndices[chestIndex]);

                int chestItemIndex = 0;
                foreach (var (type, stack) in itemsToAdd)
                {
                    Item item = new();
                    item.SetDefaults(type);
                    item.stack = stack;
                    item.Prefix(-1);
                    chest.item[chestItemIndex] = item;
                    chestItemIndex++;
                    if (chestItemIndex >= 40)
                        break;
                }
            }

            int curChest = 0;

            // search for existing chests
            for (int i = 0; i < Main.chest.Length; i++)
            {
                var chest = Main.chest[i];
                if (chest != null && Main.tile[chest.x, chest.y].TileType == ModContent.TileType<PlanksChestTile>())
                {
                    foreach (var room in _rooms)
                    {
                        if (room.Contains(chest.x, chest.y))
                        {
                            PopulateChest(curChest, chest);
                            curChest++;
                            break;
                        }
                    }
                }
            }

            // add new chests
            while (curChest < chests)
            {
                for (int i = 0; i < 10000; i++)
                {
                    var room = WorldGen.genRand.NextFromCollection(_rooms);
                    Point p = WorldGen.genRand.NextVector2FromRectangle(room).ToPoint();

                    p = FargoSoulsUtil.FindGround(p);
                    if (!SquirrelWorkshopUnsafeWalls.Types.Contains(Main.tile[p.X, p.Y - 1].WallType))
                        continue;
                    int c = WorldGen.PlaceChest(p.X, p.Y - 1, (ushort)ModContent.TileType<PlanksChestTile>(), true);
                    if (c >= 0)
                    {
                        var chest = Main.chest[c];
                        PopulateChest(curChest, chest);
                        break;
                    }
                }
                curChest++;
            }
        }
        private static int count;
        private static string[] roomPaths;
        private static Dictionary<string, Dictionary<EntranceDirection, List<Entrance>>> roomEntrances;
        private static int MaxSidewaysRooms(Point worldPos) => 14;
        public static int GenerateRoomsRecursive(Point entrance, EntranceDirection direction, int maxRooms)
        {
            List<(Point Position, EntranceDirection Direction, string PreviousRoom)> leftoverExits = [];
            List<(Point Position, EntranceDirection Direction, string PreviousRoom)> deadEndExits = [];

            GeneratePathToFinalRoom(entrance, direction, maxRooms, 0, "", leftoverExits, deadEndExits);
            return count;
        }
        private static int CountEntrances(Dictionary<EntranceDirection, List<Entrance>> dict)
        {
            int count = 0;
            foreach (var entrance in dict.Values)
            {
                count += entrance.Count;
            }
            return count;
        }
        private static EntranceDirection Opposite(EntranceDirection direction)
        {
            return direction switch
            {
                EntranceDirection.Left => EntranceDirection.Right,
                EntranceDirection.Right => EntranceDirection.Left,
                EntranceDirection.Up => EntranceDirection.Down,
                EntranceDirection.Down => EntranceDirection.Up,
                _ => EntranceDirection.Down
            };
        }
        private static (Point Position, EntranceDirection Direction, string PreviousRoom) PickPathExit(List<(Point Position, EntranceDirection Direction, string PreviousRoom)> exits, int sideways)
        {
            List<(Point Position, EntranceDirection Direction, string PreviousRoom)> weighted = [];
            foreach (var exit in exits)
            {
                if (exit.Direction == EntranceDirection.Up && exit.Position.Y <= MaxHeight + 50)
                    continue;
                if (exit.Direction == EntranceDirection.Left && sideways <= -MaxSidewaysRooms(exit.Position))
                    continue;
                if (exit.Direction == EntranceDirection.Right && sideways >= MaxSidewaysRooms(exit.Position))
                    continue;

                int weight = exit.Direction == EntranceDirection.Down && exit.Position.Y < GenVars.rockLayer ? 3 : 2;
                for (int i = 0; i < weight; i++)
                    weighted.Add(exit);
            }

            return weighted[WorldGen.genRand.Next(weighted.Count)];
        }
        private static int SidewaysOffset(int sideways, EntranceDirection direction)
        {
            if (direction == EntranceDirection.Left)
                sideways--;
            if (direction == EntranceDirection.Right)
                sideways++;
            return sideways;
        }
        private static bool GeneratePathToFinalRoom(Point entrance, EntranceDirection direction, int maxRooms, int sideways, string previousRoom, List<(Point Position, EntranceDirection Direction, string PreviousRoom)> leftoverExits, List<(Point Position, EntranceDirection Direction, string PreviousRoom)> deadEndExits)
        {

            sideways = SidewaysOffset(sideways, direction);
            EntranceDirection opposite = Opposite(direction);

            string finalRoom = roomPaths.FirstOrDefault(path => path.EndsWith("/FinalRoom"));
            if (finalRoom == null)
                return false;

            if (!ValidPosition)
                return false;

            if (maxRooms <= -3 || count >= 25)
            {
                ValidPosition = false;
                return false;
            }

            bool tryFinal = maxRooms <= 1 || (count >= 18 && WorldGen.genRand.NextBool(2) || count >= 22);
            if (tryFinal && TryGenerateSpecificRoom(entrance, direction, finalRoom, previousRoom, out Point16 finalPos, out Entrance finalEntrance))
            {
                count++;
                AddUnusedExits(deadEndExits, finalRoom, finalPos, opposite, finalEntrance, null);
                return true;
            }

            List<string> candidates = roomPaths.Where(path => path != previousRoom && path != finalRoom && roomEntrances.TryGetValue(path, out var entrances) && entrances[opposite].Count > 0 && CountEntrances(entrances) > 1).OrderBy(path => CountEntrances(roomEntrances[path]) < 3).ThenBy(_ => WorldGen.genRand.Next()).ToList();

            foreach (string roomPath in candidates)
            {
                foreach (Entrance roomEntrance in roomEntrances[roomPath][opposite].OrderBy(_ => WorldGen.genRand.Next()))
                {
                    List<(Entrance Entrance, EntranceDirection Direction)> availableExits = [];
                    foreach (var nextDirection in Enum.GetValues<EntranceDirection>())
                    {
                        if (nextDirection == EntranceDirection.Up)
                            continue;
                        if (nextDirection == EntranceDirection.Left && sideways <= -MaxSidewaysRooms(entrance))
                            continue;
                        if (nextDirection == EntranceDirection.Right && sideways >= MaxSidewaysRooms(entrance))
                            continue;

                        foreach (Entrance nextEntrance in roomEntrances[roomPath][nextDirection])
                        {
                            if (nextDirection == opposite && nextEntrance.Position == roomEntrance.Position)
                                continue;
                            availableExits.Add((nextEntrance, nextDirection));
                        }
                    }

                    if (availableExits.Count <= 0)
                        continue;

                    if (!TryGenerateSpecificRoom(entrance, direction, roomPath, previousRoom, roomEntrance, out Point16 roomPos))
                        continue;

                    count++;

                    List<(Point Position, EntranceDirection Direction, string PreviousRoom)> worldExits = [];
                    foreach (var nextExit in availableExits)
                    {
                        Point worldEntrance = new(roomPos.X + nextExit.Entrance.Position.X, roomPos.Y + nextExit.Entrance.Position.Y);
                        worldExits.Add((worldEntrance, nextExit.Direction, roomPath));
                    }

                    var pathExit = PickPathExit(worldExits, sideways);


                    if (GeneratePathToFinalRoom(pathExit.Position, pathExit.Direction, maxRooms - 1, sideways, roomPath, leftoverExits, deadEndExits))
                    {
                        AddUnusedExits(leftoverExits, roomPath, roomPos, opposite, roomEntrance, pathExit);
                        return true;
                    }
                    else
                    {
                        foreach (var worldExit in worldExits.Where(p => p.Position != pathExit.Position))
                        {
                            if (GeneratePathToFinalRoom(worldExit.Position, worldExit.Direction, maxRooms - 1, sideways, roomPath, leftoverExits, deadEndExits))
                            {
                                AddUnusedExits(leftoverExits, roomPath, roomPos, opposite, roomEntrance, worldExit);
                                return true;
                            }
                        }
                    }

                    return false;
                }
            }

            if (TryGenerateSpecificRoom(entrance, direction, finalRoom, previousRoom, out Point16 forcedFinalPos, out Entrance forcedFinalEntrance))
            {
                count++;
                AddUnusedExits(deadEndExits, finalRoom, forcedFinalPos, opposite, forcedFinalEntrance, null);
                return true;
            }

            return false;
        }
        private static void AddUnusedExits(List<(Point Position, EntranceDirection Direction, string PreviousRoom)> exits, string roomPath, Point16 roomPos, EntranceDirection usedDirection, Entrance usedEntrance, (Point Position, EntranceDirection Direction, string PreviousRoom)? chosenExit)
        {
            foreach (var nextDirection in Enum.GetValues<EntranceDirection>())
            {
                foreach (Entrance nextEntrance in roomEntrances[roomPath][nextDirection])
                {
                    if (nextDirection == usedDirection && nextEntrance.Position == usedEntrance.Position)
                        continue;

                    Point worldEntrance = new(roomPos.X + nextEntrance.Position.X, roomPos.Y + nextEntrance.Position.Y);
                    if (chosenExit.HasValue && chosenExit.Value.Position == worldEntrance && chosenExit.Value.Direction == nextDirection)
                        continue;

                    exits.Add((worldEntrance, nextDirection, roomPath));
                }
            }
        }
        private static bool TryGenerateConnectorRoom(Point entrance, EntranceDirection direction, string previousRoom, out string generatedRoom, out Point16 roomPos, out Entrance usedEntrance, int depth, List<(Point Position, EntranceDirection Direction, string PreviousRoom)> exits)
        {
            EntranceDirection opposite = Opposite(direction);
            string finalRoom = roomPaths.FirstOrDefault(path => path.EndsWith("/FinalRoom"));

            List<string> candidates = roomPaths.Where(path => path != previousRoom && path != finalRoom && roomEntrances.TryGetValue(path, out var entrances) && entrances[opposite].Count > 0 && CountEntrances(entrances) > 1).OrderBy(_ => WorldGen.genRand.Next()).ToList();
            foreach (string roomPath in candidates)
            {
                foreach (Entrance roomEntrance in roomEntrances[roomPath][opposite].OrderBy(_ => WorldGen.genRand.Next()))
                {
                    if (TryGenerateSpecificRoom(entrance, direction, roomPath, previousRoom, roomEntrance, out roomPos))
                    {
                        count++;
                        generatedRoom = roomPath;
                        usedEntrance = roomEntrance;

                        depth++;
                        if (WorldGen.genRand.NextBool((int)MathF.Pow(2, depth)))
                        {
                            foreach (var nextDirection in Enum.GetValues<EntranceDirection>())
                            {
                                var nextEntrances = roomEntrances[roomPath][nextDirection];

                                foreach (Entrance nextEntrance in nextEntrances)
                                {
                                    if (nextDirection == opposite)
                                    {
                                        continue;
                                    }

                                    Point nextWorldEntrance = new(roomPos.X + nextEntrance.Position.X, roomPos.Y + nextEntrance.Position.Y);

                                    if (TryGenerateConnectorRoom(nextWorldEntrance, nextDirection, generatedRoom, out var nextRoomPath, out var nextRoomPos, out var nextUsedEntrance, depth, exits))
                                    {
                                        AddUnusedExits(exits, nextRoomPath, nextRoomPos, Opposite(nextEntrance.Direction), nextUsedEntrance, null);
                                    }
                                }
                            }

                        }
                        return true;
                    }
                }
            }

            generatedRoom = "";
            roomPos = default;
            usedEntrance = default;
            return false;
        }
        private static bool TryGenerateDeadEnd(Point entrance, EntranceDirection direction, string previousRoom)
        {
            EntranceDirection opposite = Opposite(direction);
            string finalRoom = roomPaths.FirstOrDefault(path => path.EndsWith("/FinalRoom"));

            List<string> candidates = roomPaths.Where(path => path != previousRoom && path != finalRoom && roomEntrances.TryGetValue(path, out var entrances) && entrances[opposite].Count > 0 && CountEntrances(entrances) == 1).OrderBy(_ => WorldGen.genRand.Next()).ToList();
            foreach (string roomPath in candidates)
            {
                foreach (Entrance roomEntrance in roomEntrances[roomPath][opposite].OrderBy(_ => WorldGen.genRand.Next()))
                {
                    if (TryGenerateSpecificRoom(entrance, direction, roomPath, previousRoom, roomEntrance, out Point16 roomPos))
                    {
                        count++;
                        return true;
                    }
                }
            }

            return false;
        }
        private static bool TryGenerateSpecificRoom(Point entrance, EntranceDirection direction, string roomPath, string previousRoom, out Point16 roomPos, out Entrance usedEntrance)
        {
            EntranceDirection opposite = Opposite(direction);
            foreach (Entrance roomEntrance in roomEntrances[roomPath][opposite].OrderBy(_ => WorldGen.genRand.Next()))
            {
                if (TryGenerateSpecificRoom(entrance, direction, roomPath, previousRoom, roomEntrance, out roomPos))
                {
                    usedEntrance = roomEntrance;
                    return true;
                }
            }

            roomPos = default;
            usedEntrance = default;
            return false;
        }
        private static bool TryGenerateSpecificRoom(Point entrance, EntranceDirection direction, string roomPath, string previousRoom, Entrance roomEntrance, out Point16 roomPos)
        {
            Point16 size = StructureHelper.API.Generator.GetStructureDimensions(roomPath, FargowiltasSouls.Instance);

            roomPos = GetRoomPosition(entrance, direction, roomEntrance.Position);

            int amt = 2;
            roomPos = Offset(roomPos, direction, amt);


            Rectangle roomRect = new(roomPos.X, roomPos.Y, size.X, size.Y);

            if (!WorldGen.InWorld(roomRect.Left, roomRect.Top, 10) || !WorldGen.InWorld(roomRect.Right - 1, roomRect.Bottom - 1, 10))
            {
                return false;
            }

            if (roomPos.Y < MaxHeight)
                return false;


            if (GenVars.structures != null && !GenVars.structures.CanPlaceFixed(roomRect, AllowedTiles))
            {
                return false;
            }

            foreach (var room in cachedRooms)
            {
                if (room.Rect.Intersects(roomRect))
                    return false;
            }
            foreach (var chasm in cachedChasms)
            {
                if (chasm.ChasmRect.Intersects(roomRect))
                    return false;
            }


            MakeConnection(entrance, direction, amt);

            GenerateRoom(roomPath, roomPos, roomRect);

            return true;
        }
        public static Point16 Offset(Point16 origin, EntranceDirection direction, int amt)
        {
            return direction switch
            {
                EntranceDirection.Left => new(origin.X - amt, origin.Y),
                EntranceDirection.Right => new(origin.X + amt, origin.Y),
                EntranceDirection.Up => new(origin.X, origin.Y - amt),
                EntranceDirection.Down => new(origin.X, origin.Y + amt),
                _ => origin
            };
        }
        public static void MakeConnection(Point origin, EntranceDirection direction, int amt)
        {
            cachedConnections.Add(new(origin, direction, amt));
        }
        private static int GenerateRoomsRecursive(Point entrance, EntranceDirection direction, int maxRooms, string previousRoom, int depth)
        {
            if (maxRooms <= 0)
                return 0;

            EntranceDirection opposite = direction switch
            {
                EntranceDirection.Left => EntranceDirection.Right,
                EntranceDirection.Right => EntranceDirection.Left,
                EntranceDirection.Up => EntranceDirection.Down,
                EntranceDirection.Down => EntranceDirection.Up,
                _ => EntranceDirection.Down
            };
            List<string> candidates;
            if (depth > 2)
            {
                candidates = roomPaths.Where(path => path != previousRoom && roomEntrances.TryGetValue(path, out var entrances) && entrances[opposite].Count > 0).OrderBy(_ => WorldGen.genRand.Next()).ToList();
            }
            else
            {
                candidates = roomPaths.Where(path => path != previousRoom && roomEntrances.TryGetValue(path, out var entrances) && entrances[opposite].Count > 0 && CountEntrances(entrances) > 1).OrderBy(_ => WorldGen.genRand.Next()).ToList();
            }

            foreach (string roomPath in candidates)
            {
                var roomData = roomEntrances[roomPath][opposite];

                foreach (Entrance roomEntrance in roomData.OrderBy(_ => WorldGen.genRand.Next()))
                {

                    Point16 size = StructureHelper.API.Generator.GetStructureDimensions(roomPath, FargowiltasSouls.Instance);

                    Point16 roomPos = GetRoomPosition(entrance, direction, roomEntrance.Position);

                    int amt = 2;
                    roomPos = Offset(roomPos, direction, amt);


                    Rectangle roomRect = new(roomPos.X, roomPos.Y, size.X, size.Y);

                    if (!WorldGen.InWorld(roomRect.Left, roomRect.Top) || !WorldGen.InWorld(roomRect.Right - 1, roomRect.Bottom - 1))
                    {
                        continue;
                    }

                    if (roomPos.Y < MaxHeight)
                        continue;


                    if (GenVars.structures != null && !GenVars.structures.CanPlaceFixed(roomRect, AllowedTiles))
                    {
                        continue;
                    }

                    bool intersects = false;

                    foreach (var room in cachedRooms)
                    {
                        if (room.Rect.Intersects(roomRect))
                        {
                            intersects = true;
                            break;
                        }
                    }
                    foreach (var chasm in cachedChasms)
                    {
                        if (chasm.ChasmRect.Intersects(roomRect))
                        {
                            intersects = true;
                            break;
                        }
                    }
                    if (intersects)
                        continue;


                    MakeConnection(entrance, direction, amt);

                    GenerateRoom(roomPath, roomPos, roomRect);

                    count++;

                    foreach (var nextDirection in Enum.GetValues<EntranceDirection>())
                    {
                        var nextEntrances = roomEntrances[roomPath][nextDirection];

                        foreach (Entrance nextEntrance in nextEntrances)
                        {
                            // Don't immediately connect back through the entrance
                            // we just came through.
                            if (nextDirection == opposite)
                            {
                                continue;
                            }

                            Point nextWorldEntrance = new(roomPos.X + nextEntrance.Position.X, roomPos.Y + nextEntrance.Position.Y);

                            count += GenerateRoomsRecursive(nextWorldEntrance, nextDirection, maxRooms, roomPath, depth + 1);
                        }
                    }

                    // We successfully placed a room for this entrance.
                    // Don't try additional rooms for the same entrance.
                    break;
                }
            }

            return 0;
        }
        private static Point16 GetRoomPosition(Point worldEntrance, EntranceDirection direction, Point roomEntrance)
        {
            Point offset = direction switch
            {
                EntranceDirection.Left => new Point(-1, 0),
                EntranceDirection.Right => new Point(1, 0),
                EntranceDirection.Up => new Point(0, -1),
                EntranceDirection.Down => new Point(0, 1),
                _ => Point.Zero
            };

            return new Point16(worldEntrance.X + offset.X - roomEntrance.X, worldEntrance.Y + offset.Y - roomEntrance.Y);
        }
        #region Data
        public enum EntranceDirection
        {
            Left,
            Right,
            Up,
            Down
        }
        public struct Entrance
        {
            public Point Position; // relative to top left corner of structure; middle empty tile
            public EntranceDirection Direction;
            public Entrance(Point position, EntranceDirection direction)
            {
                Position = position;
                Direction = direction;
            }
        }
        public class WorkshopRoom
        {
            public string Name;
            public Point16 Size;
            public List<Entrance> Entrances = [];

            public WorkshopRoom(string name, Point16 size, List<Entrance> entrances)
            {
                Name = name;
                Size = size;
                Entrances = entrances;
            }
        }
        #endregion
        private static bool IsEntrance(StructureHelper.Models.StructureData data, byte[] tileData, byte[] wallData, int x, int y, int dx, int dy)
        {
            int max = dy != 0 ? 3 : 2;
            for (int i = -2; i <= max; i++)
            {
                int checkX = x + dx * i;
                int checkY = y + dy * i;

                if (checkX < 0 || checkX >= data.width || checkY < 0 || checkY >= data.height)
                {
                    return false;
                }

                int index = (checkX * data.height + checkY);

                ushort tileType = BitConverter.ToUInt16(tileData, index * 2);
                //ushort wallType = BitConverter.ToUInt16(wallData, index * 2);

                if (i == -2 || i == max)
                {
                    if (tileType <= 0)
                        return false;
                }
                else
                {
                    if (tileType > 0 && tileType != ModContent.TileType<PlanksPlatformTile>())
                    {
                        return false;
                    }
                }
            }

            return true;
        }
        public static Dictionary<string, Dictionary<EntranceDirection, List<Entrance>>> GetStructureEntrances(IEnumerable<string> structurePaths)
        {
            Mod mod = FargowiltasSouls.Instance;

            var result = new Dictionary<string, Dictionary<EntranceDirection, List<Entrance>>>();

            foreach (string path in structurePaths)
            {
                StructureHelper.Models.StructureData data = StructureHelper.API.Generator.GetStructureData(path, mod);

                var entrances = new Dictionary<EntranceDirection, List<Entrance>>
                {
                    [EntranceDirection.Left] = [],
                    [EntranceDirection.Right] = [],
                    [EntranceDirection.Up] = [],
                    [EntranceDirection.Down] = []
                };

                bool debugText = false;

                byte[] tileData = data.dataEntries["Terraria/TileTypeData"].GetData();
                byte[] wallData = data.dataEntries["Terraria/WallTypeData"].GetData();

                for (int x = 1; x < data.width - 1; x++)
                {
                    if (IsEntrance(data, tileData, wallData, x, 0, 1, 0))
                    {
                        entrances[EntranceDirection.Up].Add(new Entrance(new Point(x, 0), EntranceDirection.Up));
                        if (debugText)
                            Main.NewText("found up entrance in " + path + " with offset " + new Point(x, 0));
                    }

                    if (IsEntrance(data, tileData, wallData, x, data.height - 1, 1, 0))
                    {
                        entrances[EntranceDirection.Down].Add(new Entrance(new Point(x, data.height - 1), EntranceDirection.Down));
                        if (debugText)
                            Main.NewText("found down entrance in " + path + " with offset " + new Point(x, data.height - 1));
                    }
                }

                for (int y = 1; y < data.height - 1; y++)
                {
                    if (IsEntrance(data, tileData, wallData, 0, y, 0, 1))
                    {
                        entrances[EntranceDirection.Left].Add(new Entrance(new Point(0, y), EntranceDirection.Left));
                        if (debugText)
                            Main.NewText("found left entrance in " + path + " with offset " + new Point(0, y));
                    }

                    if (IsEntrance(data, tileData, wallData, data.width - 1, y, 0, 1))
                    {
                        entrances[EntranceDirection.Right].Add(new Entrance(new Point(data.width - 1, y), EntranceDirection.Right));
                        if (debugText)
                            Main.NewText("found right entrance in " + path + " with offset " + new Point(data.width - 1, y));
                    }
                }

                result[path.Replace(".shstruct", "")] = entrances;
            }

            return result;
        }

        #region Gen Cache
        public struct CachedRoom
        {
            public Point16 Position;
            public string Path;
            public Rectangle Rect;
            public CachedRoom(Point16 position, string path, Rectangle rect)
            {
                Position = position;
                Path = path;
                Rect = rect;
            }
            public void Generate()
            {
                Generator.GenerateStructure(Path, Position, FargowiltasSouls.Instance);

                _rooms.Add(Rect);

                // do not add tree to valid rooms list.
                if (Path != "Content/SquirrelWorkshop/Entrance1")
                    SquirrelWorkshopRooms.Add(Rect);

                if (Path == "Content/SquirrelWorkshop/Rooms/FinalRoom")
                    FinalRoomRectangle = Rect;

                if (GenVars.structures != null)
                    GenVars.structures.AddProtectedStructure(Rect);

                for (int x = 0; x < Rect.Width; x++)
                {
                    for (int y = 0; y < Rect.Height; y++)
                    {
                        Point p = new(Rect.X + x, Rect.Y + y);
                        int wallType = Main.tile[p].WallType;
                        if (wallType > 0 && SquirrelWorkshopUnsafeWalls.WallConversion.TryGetValue(wallType, out int unsafeType))
                            WorldGen.ConvertWall(p.X, p.Y, unsafeType);
                    }
                }
            }

        }
        public struct CachedChasm
        {
            public List<Point> ChasmPoints = [];
            public Rectangle ChasmRect;
            public CachedChasm(List<Point> chasmPoints, Rectangle chasmRect)
            {
                ChasmPoints = chasmPoints;
                ChasmRect = chasmRect;
            }
            public void Generate()
            {
                foreach (var chasmPointCenter in ChasmPoints)
                {
                    for (int chasmX = -3; chasmX <= 3; chasmX++)
                    {
                        Point chasmPoint = new(chasmPointCenter.X + chasmX, chasmPointCenter.Y);
                        WorldGen.KillTile(chasmPoint.X, chasmPoint.Y, noItem: true);
                        WorldGen.KillWall(chasmPoint.X, chasmPoint.Y);
                        if (Math.Abs(chasmX) <= 1) // chute
                        {
                            WorldGen.PlaceWall(chasmPoint.X, chasmPoint.Y, ModContent.WallType<LivingWoodWallUnsafe>(), true);

                        }
                        else // walls
                        {
                            WorldGen.PlaceTile(chasmPoint.X, chasmPoint.Y, TileID.LivingWood, true);
                            WorldGen.PlaceWall(chasmPoint.X, chasmPoint.Y, ModContent.WallType<LivingWoodWallUnsafe>(), true);
                        }
                    }
                }
                if (GenVars.structures != null)
                    GenVars.structures.AddProtectedStructure(ChasmRect);
            }
        }
        public struct CachedConnection
        {
            public Point Origin;
            public EntranceDirection Direction;
            public int Amount;
            public CachedConnection(Point origin, EntranceDirection direction, int amount)
            {
                Origin = origin;
                Direction = direction;
                Amount = amount;
            }
            public void Generate()
            {
                // origin is middle center
                // advance 2 tiles and fill in

                bool open = WorldGen.genRand.NextBool(3);

                Point forward = Direction switch
                {
                    EntranceDirection.Left => new(-1, 0),
                    EntranceDirection.Right => new(1, 0),
                    EntranceDirection.Up => new(0, -1),
                    EntranceDirection.Down => new(0, 1),
                    _ => new(0, 0)
                };
                bool sideways = Direction is EntranceDirection.Left or EntranceDirection.Right;
                // sideways is forward flipped
                Point side = new(forward.Y, forward.X);

                for (int i = 1; i <= Amount; i++) // forward march
                {
                    int start = WorldGen.genRand.Next(4, 7);
                    int end = WorldGen.genRand.Next(4, 7);
                    for (int j = -start; j <= end; j++) // sideways
                    {
                        Point16 pos = new(Origin.X + i * forward.X + j * side.X, Origin.Y + i * forward.Y + j * side.Y);
                        WorldGen.KillTile(pos.X, pos.Y, noItem: true);
                        WorldGen.KillWall(pos.X, pos.Y);
                        bool condition = !sideways ? Math.Abs(j) <= 1 : j <= -1 && j >= 2;
                        if (condition && open) // chute
                        {
                            WorldGen.PlaceWall(pos.X, pos.Y, ModContent.WallType<LivingWoodWallUnsafe>(), true);

                        }
                        else // walls
                        {
                            WorldGen.PlaceTile(pos.X, pos.Y, ModContent.TileType<TermiteWood>(), true);
                            WorldGen.PlaceWall(pos.X, pos.Y, ModContent.WallType<LivingWoodWallUnsafe>(), true);
                        }

                    }
                }
            }
        }
        #endregion
    }

    public class SquirrelWorkshopPlayer : ModPlayer
    {
        public override void OnEnterWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                ModPacket packet = Mod.GetPacket();

                packet.Write((byte)FargowiltasSouls.PacketID.RequestSquirrelWorkshopSync);
                packet.Write((byte)Main.LocalPlayer.whoAmI);
                packet.Send();
            }
        }
    }
}
