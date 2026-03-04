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
    public static class SoulsProjectileSets
    {
        public static SetFactory ProjectileFactory = new SetFactory(ProjectileLoader.ProjectileCount, "FargowiltasSouls/ProjectileID", Search);
        public static IdDictionary Search = IdDictionary.Create<ProjectileID, int>();
        public static bool[] PierceResistImmune = ProjectileFactory.CreateBoolSet(false,
                ProjectileID.FlyingKnife,
                ProjectileID.WeatherPainShot
                );
    }
}
