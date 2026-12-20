using FargowiltasSouls.Content.Items.Placables.Furniture.LivingWoodPlanks;
using FargowiltasSouls.Core.Systems;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace FargowiltasSouls.Content.Items.Placables
{
    public class FargoGlobalTile : GlobalTile
    {
        public override void SetStaticDefaults()
        {
            // add living wood planks beams to switch anchor
            TileObjectData SwitchAlt1 = TileObjectData.GetTileData(TileID.Switches, 0, 1);
            SwitchAlt1.AnchorAlternateTiles = SwitchAlt1.AnchorAlternateTiles.Append(ModContent.TileType<PlanksBeamTile>()).ToArray();

            TileObjectData SwitchAlt2 = TileObjectData.GetTileData(TileID.Switches, 0, 2);
            SwitchAlt2.AnchorAlternateTiles = SwitchAlt2.AnchorAlternateTiles.Append(ModContent.TileType<PlanksBeamTile>()).ToArray();
        }

        public override void Unload()
        {
            TileObjectData SwitchAlt1 = TileObjectData.GetTileData(TileID.Switches, 0, 1);
            SwitchAlt1.AnchorAlternateTiles = SwitchAlt1.AnchorAlternateTiles.Except([ModContent.TileType<PlanksBeamTile>()]).ToArray();

            TileObjectData SwitchAlt2 = TileObjectData.GetTileData(TileID.Switches, 0, 2);
            SwitchAlt2.AnchorAlternateTiles = SwitchAlt2.AnchorAlternateTiles.Except([ModContent.TileType<PlanksBeamTile>()]).ToArray();
        }

        internal static bool InGameWorld(int x, int y) => x > 39 && x < Main.maxTilesX - 39 && y > 39 && y < Main.maxTilesY - 39;
        internal static bool InWorld(int x, int y) => x >= 0 && x < Main.maxTilesX && y >= 0 && y < Main.maxTilesY;
        internal static bool NoDungeon(int x, int y) => NoBlueDungeon(x, y) && NoGreenDungeon(x, y) && NoPinkDungeon(x, y);
        internal static bool NoBlueDungeon(int x, int y)
        {
            Tile tile = Main.tile[x, y];
            return tile.TileType != TileID.BlueDungeonBrick && tile.WallType != WallID.BlueDungeonSlabUnsafe
                && tile.WallType != WallID.BlueDungeonTileUnsafe && tile.WallType != WallID.BlueDungeonUnsafe;
        }
        internal static bool NoGreenDungeon(int x, int y)
        {
            Tile tile = Main.tile[x, y];
            return tile.TileType != TileID.GreenDungeonBrick && tile.WallType != WallID.GreenDungeonSlabUnsafe
                && tile.WallType != WallID.GreenDungeonTileUnsafe && tile.WallType != WallID.GreenDungeonUnsafe;
        }
        internal static bool NoPinkDungeon(int x, int y)
        {
            Tile tile = Main.tile[x, y];
            return tile.TileType != TileID.PinkDungeonBrick && tile.WallType != WallID.PinkDungeonSlabUnsafe
                && tile.WallType != WallID.PinkDungeonTileUnsafe && tile.WallType != WallID.PinkDungeonUnsafe;
        }
        internal static bool NoUndergroundDesert(int x, int y)
        {
            int wall = Main.tile[x, y].WallType;
            return wall != WallID.Sandstone && wall != WallID.CorruptSandstone && wall != WallID.CrimsonSandstone && wall != WallID.HallowSandstone;
        }
        internal static bool PlanteraBulb(int x, int y) => Main.tile[x, y].TileType == TileID.PlanteraBulb;
        internal static bool NoTemple(int x, int y)
        {
            Tile tile = Main.tile[x, y];
            return tile.WallType != WallID.LihzahrdBrickUnsafe && tile.TileType != TileID.LihzahrdBrick
                && !(tile.TileType == TileID.ClosedDoor && tile.TileFrameY >= 594 && tile.TileFrameY <= 646);
        }
        internal static bool Temple(int x, int y) => !NoTemple(x, y);
        internal static bool TempleAndGolemIsDead(int x, int y) => !NoTemple(x, y) && NPC.downedGolemBoss;
        internal static bool NoTempleOrGolemIsDead(int x, int y) => NoTemple(x, y) || NPC.downedGolemBoss;
        internal static bool NoOrbOrAltar(int x, int y) => Main.tile[x, y].TileType != TileID.ShadowOrbs && Main.tile[x, y].TileType != TileID.DemonAltar;

        internal static bool SolidTile(int x, int y)
        {
            Tile tile = Main.tile[x, y];
            return tile.HasTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType] && !tile.IsHalfBlock
                && tile.Slope == 0 && tile.HasUnactuatedTile;
        }
        
        public override bool CanPlace(int i, int j, int type)
        {
            if (!TileID.Sets.Torch[type] && PyramidGenSystem.CoffinProtectionActive(i, j))
                return false;
            return base.CanPlace(i, j, type);
        }
        public override bool CanExplode(int i, int j, int type)
        {
            if (SolidTile(i, j) && PyramidGenSystem.CoffinProtectionActive(i, j))
                return false;
            return base.CanExplode(i, j, type);
        }
        public override bool CanKillTile(int i, int j, int type, ref bool blockDamaged)
        {
            if (SolidTile(i, j) && PyramidGenSystem.CoffinProtectionActive(i, j))
                return false;
            return base.CanKillTile(i, j, type, ref blockDamaged);
        }
        public override bool CanReplace(int i, int j, int type, int tileTypeBeingPlaced)
        {
            if (SolidTile(i, j) && PyramidGenSystem.CoffinProtectionActive(i, j))
                return false;
            return base.CanReplace(i, j, type, tileTypeBeingPlaced);
        }
    }
}