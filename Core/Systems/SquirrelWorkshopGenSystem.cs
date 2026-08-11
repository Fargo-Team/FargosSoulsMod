using Microsoft.Xna.Framework;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.WorldBuilding;

namespace FargowiltasSouls.Core.Systems
{
    public class SquirrelWorkshopGenSystem : ModSystem
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;

        public static bool ShouldGenerate = true;
        public static bool GeneratedWorkshop = false;
        public override void Load()
        {
            On_WorldGen.GrowLivingTree += GrowLivingTree_Detour;

            // todo: il edit to guarantee tree
            //IL_WorldGen.GenerateWorld += IL_GenerateWorld;
        }
        public override void PreWorldGen()
        {
            GeneratedWorkshop = false;
        }
        // IL edit to always guarantee at least 1 Livingwood Tree in generation (sometimes the rand can just roll a 0)
        private static void IL_GenerateWorld(ILContext il)
        {
            var c = new ILCursor(il);

            // todo: find the right place to emit this

            c.EmitDelegate<Func<int, int>>(count =>
            {
                if (ShouldGenerate && count == 0)
                    return 1;

                return count;
            });
        }
        public static bool GrowLivingTree_Detour(On_WorldGen.orig_GrowLivingTree orig, int i, int j, bool patch)
        {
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

                GenerateWorkshop(i, j);
                GeneratedWorkshop = true;
            }
            return orig(i, j, patch);
        }
        
        public static void GenerateWorkshop(int i, int j)
        {

            string path = "Content/WorldGeneration/SquirrelWorkshop/";
            Mod mod = FargowiltasSouls.Instance;
            float y = MathF.Min(j, MathF.Min(FargoSoulsUtil.FindGround(new Point(i - 10, j)).Y, FargoSoulsUtil.FindGround(new Point(i + 10, j)).Y));

            Point16 pos = new(i, (int)y);

            // ENTRANCE
            string pathEntrance = path + "Entrance1FINAL";
            // normalize pos to be the center of the structure at ground level
            var size = StructureHelper.API.Generator.GetStructureDimensions(pathEntrance, mod);
            Point16 entrancePos = new(pos.X - size.X / 2, pos.Y - size.Y * 4 / 5);

            StructureHelper.API.Generator.GenerateStructure(pathEntrance, entrancePos, mod);

            // ENTRANCE HUB
            string pathHub = path + "EntranceHub1FINAL";
            Point16 hubPos = new(pos.X, entrancePos.Y + size.Y); // bottom of entrance blueprint
            size = StructureHelper.API.Generator.GetStructureDimensions(pathHub, mod);
            hubPos = new(hubPos.X - size.X / 2, hubPos.Y);

            StructureHelper.API.Generator.GenerateStructure(pathHub, hubPos, mod);
        }
    }
}
