using ReLogic.Reflection;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Collections
{
    [ReinitializeDuringResizeArrays]     
    public static class SoulsProjectileSets
    {
        public static SetFactory ProjectileFactory = new SetFactory(ProjectileLoader.ProjectileCount, "FargowiltasSouls/ProjectileID", Search);
        public static IdDictionary Search = IdDictionary.Create<ProjectileID, int>();
        public static bool[] PierceResistImmune = ProjectileFactory.CreateBoolSet(false,
                ProjectileID.FlyingKnife,
                ProjectileID.CoolWhipProj,
                ProjectileID.WeatherPainShot
                );
        public static bool[] FallingTileProjectile = ProjectileFactory.CreateBoolSet(false);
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
