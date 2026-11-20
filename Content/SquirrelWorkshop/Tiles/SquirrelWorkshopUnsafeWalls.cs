using FargowiltasSouls.Content.Items.Placables.Furniture.LivingWoodPlanks;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.SquirrelWorkshop.Tiles
{
    public class SquirrelWorkshopUnsafeWalls : ModSystem
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public static HashSet<int> Types = [ModContent.WallType<PlanksPanelWallUnsafe>(), ModContent.WallType<LivingWoodWallUnsafe>(), ModContent.WallType<PlanksWallTileUnsafe>()];
        public static Dictionary<int, int> WallConversion = [];

        public override void PostSetupContent()
        {
            WallConversion.Add(ModContent.WallType<PlanksPanelWall>(), ModContent.WallType<PlanksPanelWallUnsafe>());
            WallConversion.Add(ModContent.WallType<PlanksWallTile>(), ModContent.WallType<PlanksWallTileUnsafe>());
            WallConversion.Add(WallID.LivingWood, ModContent.WallType<LivingWoodWallUnsafe>());
        }
    }
    public class PlanksPanelWallUnsafe : ModWall
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.Items.Placables.Furniture.LivingWoodPlanks.PlanksPanelWall.KEY;
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false;

            DustType = DustID.WoodFurniture;

            AddMapEntry(new Microsoft.Xna.Framework.Color(63, 46, 33));

            RegisterItemDrop(ModContent.ItemType<PlanksPanelWallItem>());
        }
    }
    public class LivingWoodWallUnsafe : ModWall
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.Items.Placables.Furniture.LivingWoodPlanks.LivingWoodWall.KEY;
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false;

            DustType = DustID.WoodFurniture;

            AddMapEntry(new Microsoft.Xna.Framework.Color(63, 46, 33));

            RegisterItemDrop(ItemID.LivingWoodWall);
        }
    }

    public class PlanksWallTileUnsafe : ModWall
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.Items.Placables.Furniture.LivingWoodPlanks.PlanksWallTile.KEY;
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false;

            DustType = DustID.WoodFurniture;

            AddMapEntry(new Microsoft.Xna.Framework.Color(63, 46, 33));
        }
    }
}
