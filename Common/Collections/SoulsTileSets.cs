using ReLogic.Reflection;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Collections
{
    [ReinitializeDuringResizeArrays]
    public static class SoulsTileSets
    {
        public static bool[] CommonTiles = TileID.Sets.Factory.CreateBoolSet(false,
                TileID.Marble,
                TileID.Granite
            );

        public static bool[] AllowedTilesForCoffinBrickfall = TileID.Sets.Factory.CreateBoolSet(false,
                TileID.SmoothSandstone,
                TileID.GoldBrick,
                TileID.SandstoneBrick,
                TileID.SandStoneSlab
            );
    }

    public class SoulsTileSystem : ModSystem
    {
        public override void PostSetupContent()
        {
            var shovel = TileID.Sets.CanBeDugByShovel;
            var stone = TileID.Sets.Conversion.Stone;
            var sand = TileID.Sets.Conversion.Sand;
            var sandstone = TileID.Sets.Conversion.HardenedSand;
            var ice = TileID.Sets.Conversion.Ice;
            var mud = TileID.Sets.Mud;

            for (int i = 0; i < SoulsTileSets.CommonTiles.Length; i++)
            {
                SoulsTileSets.CommonTiles[i] |= shovel[i] || stone[i] || sand[i] || sandstone[i] || ice[i] || mud[i];
            }
        }
    }
}
