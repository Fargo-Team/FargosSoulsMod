using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Dusts
{
    internal class MoonCurseDust : ModDust
    {
        public override string Texture => null;
        public virtual int Speed => 1;
        public override void OnSpawn(Dust dust)
        {
            dust.noGravity = true;
            int desiredVanillaDustTexture = DustID.UltraBrightTorch;
            int frameX = desiredVanillaDustTexture * 10 % 1000;
            int frameY = desiredVanillaDustTexture * 10 / 1000 * 30 + Main.rand.Next(3) * 10;
            dust.frame = new Rectangle(frameX, frameY, 8, 8);
        }
        public override bool Update(Dust dust)
        {
            //dusts dont have fields so fadein acts as the rotation
            if (dust.customData != null && dust.customData is Entity p)
            {
                Vector2 headpos = p is Player ? p.Top + (Vector2.UnitY * 10) : p.Center;
                float orbitDist = (dust.dustIndex % 3 + 1) * 20 + 20;
                Vector2 orbit = headpos + (orbitDist * Vector2.UnitX.RotatedBy(dust.fadeIn));
                if (dust.scale < 1f)
                {
                    orbit = headpos;
                    dust.scale -= 0.02f * Speed;
                }
                dust.velocity = FargoSoulsUtil.SmartAccel(dust.position, orbit, dust.velocity, 0.3f * Speed, 0.3f * Speed);
                dust.position += dust.velocity + p.position - p.oldPosition;
            }

            if (dust.alpha > 200)
                dust.alpha -= 5;
            dust.rotation += dust.velocity.ToRotation();

            float direction = dust.dustIndex % 2 == 0 ? -1f : 1f;
            dust.fadeIn += direction * MathHelper.Pi / (60f / Speed);
            if (dust.fadeIn > MathHelper.TwoPi || dust.fadeIn < -MathHelper.TwoPi)
                dust.fadeIn = 0;

            dust.scale -= 0.005f * Speed;
            if (dust.scale < 0.1f)
                dust.active = false;
            Lighting.AddLight((int)(dust.position.X / 16f), (int)(dust.position.Y / 16f), 12, dust.scale * 0.6f);
            return false;
        }

        public override Color? GetAlpha(Dust dust, Color lightColor) => new Color(255, 255, 255, 0) * ((255f - dust.alpha) / 255f);

        public override bool PreDraw(Dust dust)
        {
            float trailLength = dust.velocity.LengthSquared();
            if (trailLength > 8f)
                trailLength = 8f;

            Color drawColor = Lighting.GetColor((int)(dust.position.X + 4) / 16, (int)(dust.position.Y + 4) / 16);
            drawColor = dust.GetAlpha(drawColor);
            for (int i = 0; i < trailLength; i++)
            {
                Vector2 trailPosition = dust.position - dust.velocity * i;
                float trailScale = dust.scale * (1f - i / 8f);
                Main.spriteBatch.Draw(Texture2D.Value, trailPosition - Main.screenPosition, dust.frame, drawColor, dust.rotation, new Vector2(4f, 4f), trailScale, SpriteEffects.None, 0f);
            }
            return base.PreDraw(dust);
        }
    }

    internal class MutantFangDust : MoonCurseDust
    {
        //i assume making a dust check if mutant is alive or if the player has a debuff constantly is a bad idea
        //so its just a different dust
        public override int Speed => (int)1.8;
    }
}
