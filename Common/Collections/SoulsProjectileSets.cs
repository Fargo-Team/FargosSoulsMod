using ReLogic.Reflection;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Collections
{
    [ReinitializeDuringResizeArrays]
    public static class SoulsProjectileSets
    {
        public static bool[] PierceResistImmune = ProjectileID.Sets.Factory.CreateBoolSet(false,
                ProjectileID.FlyingKnife,
                ProjectileID.CoolWhipProj,
                ProjectileID.WeatherPainShot
                );
        public static bool[] FallingTileProjectile = ProjectileID.Sets.Factory.CreateBoolSet(false);
    }

    public class SoulsProjectileSystem : ModSystem
    {
        public override void PostSetupContent()
        {
            foreach (var TileInfo in TileID.Sets.FallingBlockProjectile)
            {
                if (TileInfo != null)
                {
                    SoulsProjectileSets.FallingTileProjectile[TileInfo.FallingProjectileType] = true;
                }
            }
        }
    }
}
