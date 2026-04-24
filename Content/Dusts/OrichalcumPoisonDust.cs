using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Dusts
{
    internal class OrichalcumPoisonDust : ModDust
    {
        public override string Texture => null;
        public override void OnSpawn(Dust dust)
        {
            dust.noGravity = true;
            int desiredVanillaDustTexture = DustID.PinkTorch;
            int frameX = desiredVanillaDustTexture * 10 % 1000;
            int frameY = desiredVanillaDustTexture * 10 / 1000 * 30 + Main.rand.Next(3) * 10;
            dust.frame = new Rectangle(frameX, frameY, 8, 8);
        }
        public override bool Update(Dust dust)
        {
            //dusts dont have fields so fadein acts as a timer for the pendulum effect
            dust.fadeIn++;
            if (Math.Round(dust.fadeIn) % 50 >= 25)
            {
                if (dust.velocity.X < 2)
                    dust.velocity.X += 0.1f;
                else dust.velocity.X = 2;
            }
            else
            {
                if (dust.velocity.X > -2)
                    dust.velocity.X -= 0.1f;
                else dust.velocity.X = -2;
            }

            dust.alpha -= 50;
            dust.rotation -= dust.velocity.X * 0.4f;
            dust.scale *= 0.95f;
            if (dust.scale < 0.1f)
                dust.active = false;

            dust.position += dust.velocity;

            return false;
        }

        public override Color? GetAlpha(Dust dust, Color lightColor) => new Color(255, 255, 255, 0) * ((255f - dust.alpha) / 255f);

        public override bool PreDraw(Dust dust)
        {
            return base.PreDraw(dust);
        }
    }
}
