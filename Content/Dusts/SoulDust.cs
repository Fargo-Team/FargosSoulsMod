using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Dusts
{
    internal class SoulDust : ModDust
    {
        public override void SetStaticDefaults()
        {
            UpdateType = DustID.ShimmerSpark;
        }
        public override bool Update(Dust dust)
        {
            return true;
        }
        public override Color? GetAlpha(Dust dust, Color lightColor) => Color.White;
    }
}
