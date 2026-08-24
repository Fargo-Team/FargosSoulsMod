using FargowiltasSouls.Content.Items.Placables.Furniture.LivingWoodPlanks;
using StructureHelper.API;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace FargowiltasSouls.Core.Systems
{
    public class SquirrelWorkshopGenSystem : ModSystem
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;

        public static bool ShouldGenerate = true;
        public static bool GeneratedWorkshop = false;
        public static Point WorkshopGenPos = Point.Zero;
        // Living tree is guaranteed in IL edit file
        public override void Load()
        {
            On_WorldGen.GrowLivingTree += GrowLivingTree_Detour;
        }
        public override void PreWorldGen()
        {
            GeneratedWorkshop = false;
        }
        public static bool GrowLivingTree_Detour(On_WorldGen.orig_GrowLivingTree orig, int i, int j, bool patch)
        {
            ShouldGenerate = false;
            if (ShouldGenerate && !GeneratedWorkshop)
            {
                // vanilla checks
                if (!WorldGen.SolidTile(i, j + 1))
                    return false;

                if (Main.tile[i, j].HasTile)
                    return false;

                if (Main.tile[i, j + 1].TileType != 0 && Main.tile[i, j + 1].TileType != 2 && Main.tile[i, j + 1].TileType != 1 && Main.tile[i, j + 1].TileType != 40 && !TileID.Sets.Ore[Main.tile[i, j + 1].TileType] && (!WorldGen.remixWorldGen || !WorldGen.notTheBees || (Main.tile[i, j + 1].TileType != 60 && Main.tile[i, j + 1].TileType != 59)))
                    return false;

                if (j < 150)
                    return false;

                int num3 = i - WorldGen.genRand.Next(2, 3);
                int num4 = i + WorldGen.genRand.Next(2, 3);
                if (WorldGen.genRand.Next(5) == 0)
                {
                    if (WorldGen.genRand.Next(2) == 0)
                        num3--;
                    else
                        num4++;
                }

                int num5 = num4 - num3;
                bool flag = num5 >= 4;
                int num6 = i - 50;
                int num7 = i + 50;
                if (patch)
                {
                    num6 = i - 20;
                    num7 = i + 20;
                    num3 = i - WorldGen.genRand.Next(1, 3);
                    num4 = i + WorldGen.genRand.Next(1, 3);
                    flag = num5 >= 4;
                }

                for (int k = num6; k <= num7; k++)
                {
                    for (int l = 5; l < j - 5; l++)
                    {
                        if (Main.tile[k, l].HasTile)
                        {
                            if (!patch)
                                return false;

                            int type = Main.tile[k, l].TileType;
                            if (type != 2 && type != 0 && type != 1 && type != 191 && type != 192)
                                return false;
                        }
                    }
                }

                if (!(WorldGen.InWorld(i - 80, j) && WorldGen.InWorld(i + 80, j)))
                    return false;

                WorkshopGenPos = new(i, j);
                GeneratedWorkshop = true;
                return true;
            }
            return orig(i, j, patch);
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
            
       
        private int getStepIndex(List<GenPass> tasks, string name) // lazily copied from bobw
        {
            return tasks.FindIndex(genPass => genPass.Name.Equals(name));
        }
        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            tasks.Insert(getStepIndex(tasks, "Sunflowers") + 1, new PassLegacy("SquirrelWorkshop", SquirrelWorkshop));
        }
        public static void SquirrelWorkshop(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = Language.GetTextValue("Mods.FargowiltasSouls.UI.SquirrelWorkshopGen");

            if (ShouldGenerate && GeneratedWorkshop && WorkshopGenPos != Point.Zero)
            {
                GenerateWorkshop(WorkshopGenPos.X, WorkshopGenPos.Y);
            }
        }
        public static void GenerateWorkshop(int i, int j)
        {
            string path = "Content/WorldGeneration/SquirrelWorkshop/";
            Mod mod = FargowiltasSouls.Instance;
            float y = MathF.Min(j, MathF.Min(FargoSoulsUtil.FindGround(new Point(i - 10, j)).Y, FargoSoulsUtil.FindGround(new Point(i + 10, j)).Y));

            Point16 pos = new(i, (int)y);

            // ENTRANCE
            string pathEntrance = path + "Entrance1";
            // normalize pos to be the center of the structure at ground level
            var size = StructureHelper.API.Generator.GetStructureDimensions(pathEntrance, mod);
            Point16 entrancePos = new(pos.X - size.X / 2, pos.Y - size.Y * 4 / 5);

            StructureHelper.API.Generator.GenerateStructure(pathEntrance, entrancePos, mod);
            int chasm = WorldGen.genRand.Next(24, 36);
            int nextSwitch = WorldGen.genRand.Next(6, 10);
            for (int chasmY = 0; chasmY < chasm; chasmY++)
            {
                nextSwitch--;
                if (nextSwitch <= 0)
                {
                    pos = new(pos.X + (WorldGen.genRand.NextBool() ? 1 : -1), pos.Y);
                    nextSwitch = WorldGen.genRand.Next(6, 10);
                }
                for (int chasmX = -3; chasmX <= 3; chasmX++)
                {
                    Point chasmPoint = new(pos.X + chasmX, entrancePos.Y + size.Y + chasmY);
                    Main.tile[chasmPoint].ClearTile();
                    if (Math.Abs(chasmX) <= 1) // chute
                    {
                        WorldGen.PlaceWall(chasmPoint.X, chasmPoint.Y, WallID.LivingWood, true);
                        
                    }
                    else // walls
                    {
                        WorldGen.PlaceTile(chasmPoint.X, chasmPoint.Y, TileID.LivingWood, true);
                        WorldGen.PlaceWall(chasmPoint.X, chasmPoint.Y, WallID.LivingWood, true);
                    }
                }

            }

            // ENTRANCE HUB
            string pathHub = path + "EntranceHub1";
            Point16 hubPos = new(pos.X, entrancePos.Y + size.Y + chasm); // bottom of entrance blueprint + chasm
            size = StructureHelper.API.Generator.GetStructureDimensions(pathHub, mod);
            hubPos = new(hubPos.X - size.X / 2, hubPos.Y);

            StructureHelper.API.Generator.GenerateStructure(pathHub, hubPos, mod);

            // GET DIRECTION DICT

            string roomsDirectory = "Content/WorldGeneration/SquirrelWorkshop/Rooms";
            string[] tempRoomPaths = FargowiltasSouls.Instance.GetFileNames().Where(x => x.StartsWith(roomsDirectory + "/") && x.EndsWith(".shstruct")).ToArray();
            for (int z = 0; z < tempRoomPaths.Length; z++)
            {
                tempRoomPaths[z] = tempRoomPaths[z].Replace(".shstruct", "");
            }

            var dict = GetStructureEntrances(tempRoomPaths);

            // start at left entrance and go
            count = 0;
            roomPaths = tempRoomPaths; //[roomsDirectory + "/Squirrel_Workshop_fightLRUD", roomsDirectory + "/Squirrel_Workshop_FightLR"];
            roomEntrances = dict;
            GenerateFromCore(new(hubPos.X, hubPos.Y), new(size.X, size.Y));
        }
        public static void GenerateFromCore(Point topLeft, Point size)
        {
            bool Empty(int i, int j) => !Main.tile[i, j].HasTile && Main.tile[i, j].WallType == WallID.LivingWood;
            bool VerticalEntrance(int i, int j)
            {
                return Empty(i, j) && Empty(i, j - 1) && Empty(i, j + 1) && !Empty(i, j - 2) && !Empty(i, j + 2);
            }
            for (int y = 0; y < size.Y; y++)
            {
                Point p = new(topLeft.X, topLeft.Y + y);
                if (VerticalEntrance(p.X, p.Y))
                {
                    GenerateRoomsRecursive(p, EntranceDirection.Left, 5);
                }
                count = 0;
                p = new(topLeft.X + (size.X - 1), topLeft.Y + y);
                if (VerticalEntrance(p.X, p.Y))
                {
                    GenerateRoomsRecursive(p, EntranceDirection.Right, 5);
                }
            }
        }
        private static int count;
        private static string[] roomPaths;
        private static Dictionary<string, Dictionary<EntranceDirection, List<Entrance>>> roomEntrances;
        public static int GenerateRoomsRecursive(Point entrance, EntranceDirection direction, int maxRooms)
        {
            return GenerateRoomsRecursive(entrance, direction, maxRooms, "", 0);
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
                _ => throw new ArgumentOutOfRangeException()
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
                if (count >= maxRooms)
                    break;
                var roomData = roomEntrances[roomPath][opposite];

                foreach (Entrance roomEntrance in roomData
                    .OrderBy(_ => WorldGen.genRand.Next()))
                {
                    if (count >= maxRooms)
                        break;

                    Point16 size = StructureHelper.API.Generator.GetStructureDimensions(
                        roomPath,
                        FargowiltasSouls.Instance);

                    Point16 roomPos = GetRoomPosition(entrance, direction, roomEntrance.Position);

                    int amt = 2;
                    roomPos = Offset(roomPos, direction, amt);

                    Rectangle roomRect = new(
                        roomPos.X,
                        roomPos.Y,
                        size.X,
                        size.Y);

                    if (!WorldGen.InWorld(
                            roomRect.Left,
                            roomRect.Top) ||
                        !WorldGen.InWorld(
                            roomRect.Right - 1,
                            roomRect.Bottom - 1))
                    {
                        Main.NewText("outside world");
                        continue;
                    }

                    
                    if (GenVars.structures != null && !GenVars.structures.CanPlace(roomRect))
                    {
                        Main.NewText("no can do at " + roomPos);
                        continue;
                    }
                    
                        

                    StructureHelper.API.Generator.GenerateStructure(roomPath, roomPos, FargowiltasSouls.Instance);

                    if (GenVars.structures != null)
                        GenVars.structures.AddProtectedStructure(roomRect);

                    count++;

                    if (count >= maxRooms)
                        break;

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

                            Point nextWorldEntrance = new(
                                roomPos.X + nextEntrance.Position.X,
                                roomPos.Y + nextEntrance.Position.Y);
                            Main.NewText(nextDirection);
                            count += GenerateRoomsRecursive(
                                nextWorldEntrance,
                                nextDirection,
                                maxRooms,
                                "",
                                depth + 1);

                            if (count >= maxRooms)
                                break;
                        }

                        if (count >= maxRooms)
                            break;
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

            return new Point16(
                worldEntrance.X + offset.X - roomEntrance.X,
                worldEntrance.Y + offset.Y - roomEntrance.Y);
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
            for (int i = -2; i <= 2; i++)
            {
                int checkX = x + dx * i;
                int checkY = y + dy * i;

                if (checkX < 0 || checkX >= data.width || checkY < 0 || checkY >= data.height)
                {
                    return false;
                }

                int index = (checkX * data.height + checkY);

                ushort tileType = BitConverter.ToUInt16(tileData, index * 2);
                ushort wallType = BitConverter.ToUInt16(wallData, index * 2);

                if (i == -2 || i == 2)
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
    }
}
