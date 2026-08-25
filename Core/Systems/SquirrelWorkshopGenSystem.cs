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
        public override void PreWorldGen()
        {
            GeneratedWorkshop = false;
        }
        public override void PostUpdateEverything()
        {
            base.PostUpdateEverything();

            if (Main.mouseLeft && Main.mouseLeftRelease)
            {
                Point p = Main.MouseWorld.ToTileCoordinates();

                int wallType = Main.tile[p].WallType;
                if (wallType > 0 && SquirrelWorkshopUnsafeWalls.WallConversion.TryGetValue(wallType, out int unsafeType))
                {
                    WorldGen.ConvertWall(p.X, p.Y, unsafeType);
                }
                    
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
            if (!ShouldGenerate)
                return;
            progress.Message = Language.GetTextValue("Mods.FargowiltasSouls.UI.SquirrelWorkshopGen");

            string path = "Content/WorldGeneration/SquirrelWorkshop/";
            Mod mod = FargowiltasSouls.Instance;

            int attempts = 15000;

            for (int attempt = 0; attempt < attempts; attempt++)
            {
                int deadzone = 400;

                int x = GenVars.dungeonSide > 0 ? WorldGen.genRand.Next(200, Main.maxTilesX / 2 - deadzone) : WorldGen.genRand.Next(Main.maxTilesX / 2 + deadzone, Main.maxTilesX - 200);
                if (x < 200 || x > Main.maxTilesX - 200)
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
            if (!GeneratedWorkshop)
            {
                for (int attempt = 0; attempt < attempts; attempt++)
                {
                    int deadzone = 100;

                    int x = GenVars.dungeonSide > 0 ? WorldGen.genRand.Next(Main.maxTilesX / 2 - deadzone * 6, Main.maxTilesX / 2 - deadzone) : WorldGen.genRand.Next(Main.maxTilesX / 2 + deadzone, Main.maxTilesX / 2 + deadzone * 6);
                    if (x < 200 || x > Main.maxTilesX - 200)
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
            Generator.GenerateStructure(path, pos, FargowiltasSouls.Instance);

            if (GenVars.structures != null)
                GenVars.structures.AddProtectedStructure(rect);

            
            for (int x = 0; x < rect.Width; x++)
            {
                for (int y = 0; y < rect.Height; y++)
                {
                    Point p = new(rect.X + x, rect.Y + y);
                    int wallType = Main.tile[p].WallType;
                    if (wallType > 0 && SquirrelWorkshopUnsafeWalls.WallConversion.TryGetValue(wallType, out int unsafeType))
                        WorldGen.ConvertWall(p.X, p.Y, unsafeType);
                }
            }
            
        }
        public static bool GenerateWorkshop(int i, int j)
        {
            string path = "Content/WorldGeneration/SquirrelWorkshop/";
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

            if (Math.Abs(left.Y - right.Y) > 16)
                return false;

            if (Main.tile[left.X, left.Y + 1].TileType is not TileID.Dirt or TileID.Grass || Main.tile[right.X, right.Y + 1].TileType is not TileID.Dirt or TileID.Grass)
                return false;

            float y = MathF.Min(left.Y, right.Y);

            Point16 pos = new(i, (int)y);

            // ENTRANCE
            // normalize pos to be the center of the structure at ground level
            Point16 entrancePos = new(pos.X - size.X / 2, pos.Y - size.Y * 4 / 5);
            Rectangle rect = new(entrancePos.X, entrancePos.Y, size.X, size.Y);
            int extendX = 20;
            int extendY = 60;
            Rectangle rectExtended = new(entrancePos.X - extendX, entrancePos.Y, size.X + extendX * 2, size.Y + extendY);
            // other basic checks
            if (GenVars.structures != null && !GenVars.structures.CanPlace(rectExtended, TileID.Sets.GeneralPlacementTiles, 2))
                return false;

            GenerateRoom(pathEntrance, entrancePos, rect);

            int chasm = WorldGen.genRand.Next(60, 80);
            int nextSwitch = WorldGen.genRand.Next(6, 10);

            MaxHeight = entrancePos.Y + size.Y + chasm / 2;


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

            Rectangle chasmRect = new(pos.X - 2, entrancePos.Y + size.Y + 2, 4, chasm - 4);
            if (GenVars.structures != null)
                GenVars.structures.AddProtectedStructure(chasmRect);

            // ENTRANCE HUB
            string pathHub = path + "EntranceHub1";
            Point16 hubPos = new(pos.X, entrancePos.Y + size.Y + chasm); // bottom of entrance blueprint + chasm
            size = StructureHelper.API.Generator.GetStructureDimensions(pathHub, mod);
            hubPos = new(hubPos.X - size.X / 2, hubPos.Y);

            rect = new(hubPos.X, hubPos.Y, size.X, size.Y);
            GenerateRoom(pathHub, hubPos, rect);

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
            return true;
        }
        public static void GenerateFromCore(Point topLeft, Point size)
        {
            bool Empty(int i, int j) => !Main.tile[i, j].HasTile && (Main.tile[i, j].WallType == WallID.LivingWood || SquirrelWorkshopUnsafeWalls.Types.Contains(Main.tile[i, j].WallType));
            bool VerticalEntrance(int i, int j)
            {
                return Empty(i, j) && Empty(i, j - 1) && Empty(i, j + 1) && !Empty(i, j - 2) && !Empty(i, j + 2);
            }
            for (int y = 0; y < size.Y; y++)
            {
                Point p = new(topLeft.X, topLeft.Y + y);
                if (VerticalEntrance(p.X, p.Y))
                {
                    GenerateRoomsRecursive(p, EntranceDirection.Left, 15);
                }
                count = 0;
                p = new(topLeft.X + (size.X - 1), topLeft.Y + y);
                if (VerticalEntrance(p.X, p.Y))
                {
                    GenerateRoomsRecursive(p, EntranceDirection.Right, 15);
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
        public static void MakeConnection(Point origin, EntranceDirection direction, int amt)
        {
            // origin is middle center
            // advance 2 tiles and fill in

            Point forward = direction switch
            {
                EntranceDirection.Left => new(-1, 0),
                EntranceDirection.Right => new(1, 0),
                EntranceDirection.Up => new(0, -1),
                EntranceDirection.Down => new(0, 1),
                _ => new(0, 0)
            };
            // sideways is forward flipped
            Point side = new(forward.Y, forward.X);

            for (int i = 1; i <= amt; i++) // forward march
            {
                int start = WorldGen.genRand.Next(2, 4);
                int end = WorldGen.genRand.Next(2, 4);
                for (int j = -start; j <= end; j++) // sideways
                {
                    Point16 pos = new(origin.X + i * forward.X + j * side.X, origin.Y + i * forward.Y + j * side.Y);
                    WorldGen.KillTile(pos.X, pos.Y, noItem: true);
                    WorldGen.KillWall(pos.X, pos.Y);
                    if (Math.Abs(j) <= 1) // chute
                    {
                        WorldGen.PlaceWall(pos.X, pos.Y, ModContent.WallType<LivingWoodWallUnsafe>(), true);

                    }
                    else // walls
                    {
                        WorldGen.PlaceTile(pos.X, pos.Y, TileID.LivingWood, true);
                        WorldGen.PlaceWall(pos.X, pos.Y, ModContent.WallType<LivingWoodWallUnsafe>(), true);
                    }

                }
            }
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
                if (count >= maxRooms)
                    break;
                var roomData = roomEntrances[roomPath][opposite];

                foreach (Entrance roomEntrance in roomData.OrderBy(_ => WorldGen.genRand.Next()))
                {
                    if (count >= maxRooms)
                        break;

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

                    
                    if (GenVars.structures != null && !GenVars.structures.CanPlace(roomRect))
                    {
                        continue;
                    }


                    MakeConnection(entrance, direction, amt);

                    GenerateRoom(roomPath, roomPos, roomRect);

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

                            Point nextWorldEntrance = new(roomPos.X + nextEntrance.Position.X, roomPos.Y + nextEntrance.Position.Y);

                            count += GenerateRoomsRecursive(nextWorldEntrance, nextDirection, maxRooms, roomPath, depth + 1);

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
                //ushort wallType = BitConverter.ToUInt16(wallData, index * 2);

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
