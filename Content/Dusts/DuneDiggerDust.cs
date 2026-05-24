using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Dusts
{
    internal class DuneDiggerDust : ModDust
    {
        public override string Texture => null;
        public override void OnSpawn(Dust dust)
        {
            int desiredVanillaDustTexture = DustID.YellowStarfish;
            int frameX = desiredVanillaDustTexture * 10 % 1000;
            int frameY = desiredVanillaDustTexture * 10 / 1000 * 30 + Main.rand.Next(3) * 10;
            dust.frame = new Rectangle(frameX, frameY, 8, 8);
            UpdateType = DustID.YellowStarfish;
        }
        public override Color? GetAlpha(Dust dust, Color lightColor) => Color.Lerp(lightColor, Color.White, 0.4f);
    }
}
