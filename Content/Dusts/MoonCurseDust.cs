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
            if (dust.customData != null && dust.customData is Player p)
            {
                Vector2 headpos = p.EyePosition() + (Vector2.UnitY * 3);
                Vector2 orbit = headpos + (60 * Vector2.UnitX.RotatedBy(dust.fadeIn));
                if (dust.scale < 1f)
                {
                    orbit = headpos;
                    dust.scale -= 0.02f;
                }
                dust.velocity = FargoSoulsUtil.SmartAccel(dust.position, orbit, dust.velocity, 0.3f, 0.3f);
                dust.position += dust.velocity + p.position - p.oldPosition;
            }

            if (dust.alpha > 200)
                dust.alpha -= 5;
            dust.rotation += dust.velocity.ToRotation();

            dust.fadeIn += MathHelper.Pi / 60;
            if (dust.fadeIn > MathHelper.TwoPi)
                dust.fadeIn = 0;

            dust.scale -= 0.005f;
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
            //Main.spriteBatch.UseBlendState(BlendState.Additive);
            for (int i = 0; i < trailLength; i++)
            {
                Vector2 trailPosition = dust.position - dust.velocity * i;
                float trailScale = dust.scale * (1f - i / 8f);
                Main.spriteBatch.Draw(Texture2D.Value, trailPosition - Main.screenPosition, dust.frame, drawColor, dust.rotation, new Vector2(4f, 4f), trailScale, SpriteEffects.None, 0f);
            }
            return base.PreDraw(dust);
        }
    }
}
