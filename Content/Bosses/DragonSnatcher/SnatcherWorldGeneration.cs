using FargowiltasSouls.Core.Systems;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.WorldBuilding;

namespace FargowiltasSouls.Content.Bosses.DragonSnatcher
{
    public class SnatcherWorldGeneration : ModSystem
    {
        public static bool ShouldGenerate = true;
        public static List<Vector2> SnatcherPos = new List<Vector2>();
        public override void SaveWorldData(TagCompound tag)
        {
            tag.Add("SnatcherPos", SnatcherPos);
            base.SaveWorldData(tag);
        }
        public override void LoadWorldData(TagCompound tag)
        {
            if (tag.ContainsKey("SnatcherPos"))
                SnatcherPos = (List<Vector2>)tag.GetList<Vector2>("SnatcherPos");
            base.LoadWorldData(tag);
        }
        public override void ClearWorld()
        {
            SnatcherPos = new List<Vector2>();
            base.ClearWorld();
        }
        public override void NetSend(BinaryWriter writer)
        {
            writer.Write7BitEncodedInt(SnatcherPos.Count);
            for (int i = 0; i < SnatcherPos.Count; i++)
            {
                writer.WriteVector2(SnatcherPos[i]);
            }
            base.NetSend(writer);
        }
        public override void NetReceive(BinaryReader reader)
        {
            int count = reader.Read7BitEncodedInt();
            for (int i = 0; i < count; i++)
            {
                SnatcherPos.Add(reader.ReadVector2());
            }
            base.NetReceive(reader);
        }
        public override void PostUpdateWorld()
        {
            for (int p = 0; p < Main.maxPlayers; p++)
            {
                Player player = Main.player[p];
                if (player.Alive() && !CreativePowerManager.Instance.GetPower<CreativePowers.SpawnRateSliderPerPlayerPower>().GetShouldDisableSpawnsFor(player.whoAmI))
                {
                    for (int i = 0; i < SnatcherPos.Count; i++)
                    {
                        bool canSpawn = true;
                        if (player.Distance(SnatcherPos[i]) < 1800 && player.Distance(SnatcherPos[i]) > 1000)
                        {
                            foreach (NPC n in Main.ActiveNPCs)
                            {
                                if (n.type == ModContent.NPCType<DragonSnatcher>() && n.Distance(SnatcherPos[i]) < 3000)
                                {
                                    canSpawn = false;
                                    break;
                                }
                            }
                            if (canSpawn)
                            {
                                NPC n = NPC.NewNPCDirect(NPC.GetSource_NaturalSpawn(), (int)SnatcherPos[i].X, (int)SnatcherPos[i].Y + 16, ModContent.NPCType<DragonSnatcher>());
                                ((DragonSnatcher)n.ModNPC).DenPos = SnatcherPos[i];
                            }
                        }

                    }
                }
            }
        }
        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int shrinesIndex = tasks.FindIndex(genpass => genpass.Name.Equals("Jungle Trees"));
            Logging.PublicLogger.Debug("shrines index: " + shrinesIndex);
            if (shrinesIndex != -1)
            {
                tasks.Insert(shrinesIndex + 1, new DragonSnatcherDenGenPass("Snatcher dens", 100f));
            }
            base.ModifyWorldGenTasks(tasks, ref totalWeight);
        }

        //public static bool JustPressed(Keys key)
        //{
        //    return Main.keyState.IsKeyDown(key) && !Main.oldKeyState.IsKeyDown(key);
        //}

        //public override void PostUpdateWorld()
        //{
        //    //if (JustPressed(Keys.D1))
        //        //MakeSnatcherDen((int)Main.MouseWorld.X / 16, (int)Main.MouseWorld.Y / 16);
        //}

        public static void MakeSnatcherDen(int x, int y)
        {

            for (int i = -30; i < 30; i++)
            {
                for (int j = -30; j < 0; j++)
                {
                    //checks against an oval instead to trick the math into making it an oval in the other way
                    Vector2 pos = new Point(x, y).ToWorldCoordinates() + new Vector2(i * 16, j * 28);
                    Point poss = new Point(x + i, y + j);
                    if (pos.Distance(new Point(x, y).ToWorldCoordinates()) < 30 * 16)
                        WorldGen.digTunnel(poss.X, poss.Y, 0, 0, 1, 4);
                }
            }
            fillGround(33, 0);
            fillGround(30, 1);
            fillGround(25, 2);
            fillGround(18, 3);
            fillGround(10, 4);
            WorldGen.AddBuriedChest(x, y, Style: 10, chestTileType: 21, contain: WorldGen.genRand.Next([ItemID.FlowerBoots, ItemID.FiberglassFishingPole, ItemID.StaffofRegrowth, ItemID.FeralClaws, ItemID.AnkletoftheWind, ItemID.Boomstick]));
            placeRandomObjects(TileID.Campfire, 3, [0]);
            placeRandomObjects(TileID.LargePiles, 3, [0, 1, 2, 3, 4, 5, 6]);
            placeRandomObjects(TileID.LargePiles, 3, [18, 19, 20, 21]);

            for (int i = -8; i < 8; i++)
            {
                WorldGen.PlaceTile(x + i, y + 4, TileID.Mudstone, forced: true);
                if (i > -8 && i < 7)
                {
                    WorldGen.KillWall(x + i, y + 3);
                    WorldGen.PlaceWall(x + i, y + 3, WallID.MudstoneBrick);
                }
            }
            for (int i = -5; i < 5; i++)
            {
                WorldGen.PlaceTile(x + i, y + 5, TileID.Mudstone, forced: true);
                WorldGen.KillWall(x + i, y + 2);
                WorldGen.PlaceWall(x + i, y + 2, WallID.MudstoneBrick);

            }
            void placeRandomObjects(int type, int amount, int[] styles)
            {
                int numBones = 0;
                int attempts = 20;
                while (numBones < amount && attempts > 0) //repeat until success because can try to place campfire on a ledge which fails
                {
                    attempts--;

                    int offset = WorldGen.genRand.NextBool() ? WorldGen.genRand.Next(-30, -3) : WorldGen.genRand.Next(3, 30);//avoid chest spot

                    Point pos = new Point(x + offset, y);

                    while (!WorldGen.SolidTile(Main.tile[pos + new Point(0, 1)])) pos.Y++;
                    WorldGen.PlaceTile(pos.X, pos.Y, type, style: WorldGen.genRand.Next(styles));
                    if (Main.tile[pos].TileType == type)
                    {
                        if (type == TileID.Campfire) WorldGen.TryToggleLight(pos.X, pos.Y, false, false);
                        numBones++;
                    }
                }
            }
            void fillGround(int width, int depth)
            {
                for (int i = -width; i < width; i++)
                {
                    for (int j = 0; j < depth; j++)
                    {
                        WorldGen.KillTile(x + i, y + j, noItem: true);
                    }
                    for (int j = depth; j < depth + 5; j++)
                    {
                        WorldGen.PlaceTile(x + i, y + j, TileID.Mud, forced: true);
                        if (j == depth)
                        {
                            WorldGen.PlaceTile(x + i, y + j, TileID.JungleGrass, forced: true);
                        }
                    }
                }
            }
        }
    }
    public class DragonSnatcherDenGenPass : GenPass
    {
        public DragonSnatcherDenGenPass(string name, double loadWeight) : base(name, loadWeight) { }
        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            if (!SnatcherWorldGeneration.ShouldGenerate)
                return;
            progress.Message = Language.GetTextValue("Mods.FargowiltasSouls.Message.WorldGen.SnatcherDen");
            int numDens = 0;
            int attempts = 2000;
            Logging.PublicLogger.Debug("attempting snatchers");
            int size = WorldGen.GetWorldSize();
            //4 on large worlds 3 otherwise
            while (numDens < (size == 2 ? 4 : 3) && attempts > 0)
            {
                attempts--;
                int x = WorldGen.genRand.Next(0, Main.maxTilesX);
                int y = WorldGen.genRand.Next((int)Main.worldSurface + 200, Main.UnderworldLayer);
                bool canGen = true;
                bool inJungle = false;
                int[] disallowedTiles = [TileID.Mudstone, TileID.RichMahogany, TileID.GoldBrick, TileID.IridescentBrick, TileID.TinBrick, TileID.LihzahrdBrick, TileID.Hive];
                if ((Main.tile[x, y].TileType != TileID.Mud && Main.tile[x, y].TileType != TileID.JungleGrass) || !GenVars.structures.CanPlace(new Rectangle(x - 20, y - 20, 40, 40)))
                {
                    canGen = false;
                }
                else
                {
                    for (int i = x - 20; i < x + 20; i++)
                    {
                        for (int j = y - 20; j < y + 20; j++)
                        {
                            if (disallowedTiles.Contains(Main.tile[i, j].TileType) || (j < y + 5 && Main.tile[i, j].LiquidAmount > 0))
                            {
                                canGen = false;
                                break;
                            }
                            if (Main.tile[i, j].TileType == TileID.JungleGrass)
                            {
                                inJungle = true;
                            }
                        }
                    }
                }
                if (canGen && inJungle)
                {
                    Logging.PublicLogger.Debug("placed snatcher at: " + x + ", " + y);
                    SnatcherWorldGeneration.MakeSnatcherDen(x, y);
                    GenVars.structures.AddProtectedStructure(new Rectangle(x - 30, y - 25, 60, 30));
                    SnatcherWorldGeneration.SnatcherPos.Add(new Point(x, y + 4).ToWorldCoordinates());
                    numDens++;
                }
            }



        }
    }
}
