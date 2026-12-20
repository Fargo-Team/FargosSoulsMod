using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Dusts
{
    public class DuneDiggerDust : ModDust
    {
        public override string Texture => null;
        public override void OnSpawn(Dust dust)
        {
            dust.SetDustTexture(DustID.YellowStarfish);
            UpdateType = DustID.YellowStarfish;
        }
        public override Color? GetAlpha(Dust dust, Color lightColor) => Color.Lerp(lightColor, Color.White, 0.4f);
    }
}
