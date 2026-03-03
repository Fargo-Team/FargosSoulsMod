using ReLogic.Reflection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Collections
{
    [ReinitializeDuringResizeArrays]
    public static class SoulsTileSets
    {
        public static SetFactory TileFactory = new SetFactory(TileLoader.TileCount, "FargowiltasSouls/TileID", Search);
        public static IdDictionary Search = IdDictionary.Create<TileID, int>();

        public static bool[] CommonTiles = TileFactory.CreateBoolSet(false,
                TileID.Marble,
                TileID.Granite
            );

        public static bool[] AllowedTilesForCoffinBrickfall = TileFactory.CreateBoolSet(false,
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
