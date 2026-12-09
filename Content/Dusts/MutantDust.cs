using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Dusts
{
    public class MutantDust : ModDust
    {
        public override string Texture => FargoTexture.Content.Bosses.MutantBoss.MutantDust.KEY;
        public override void OnSpawn(Dust dust)
        {
            dust.noGravity = true;
            if (Main.rand.NextBool(4))
                dust.frame.X = 16;
            else
                dust.frame.X = 0;
            dust.frame.Y = Main.rand.Next(3) * 16;
            dust.frame = new Rectangle(dust.frame.X, dust.frame.Y, 16, 16);
        }

        public override bool Update(Dust dust)
        {
            if (dust.customData != null && dust.customData is float dir)
                dust.velocity = dust.velocity.RotatedBy(dir / 15);
            return true;
        }

        public static void ExplosionDust(int loops, Vector2 position, int width, int height, float scale = 1f, float velocityMult = 10f, bool secondLoop = true, bool blue = false)
        {
            for (int i = 0; i < loops; i++)
            {
                Dust big = Dust.NewDustDirect(position, width, height, blue ? ModContent.DustType<MutantDust>() : ModContent.DustType<MutantDustCyan>(), Scale: scale * Main.rand.NextFloat(0.5f, 1f));
                big.velocity *= velocityMult;
                big.customData = Main.rand.NextBool() ? 1f : -1f;

                if (secondLoop)
                {
                    Dust small = Dust.NewDustDirect(position, width, height, blue ? ModContent.DustType<MutantDust>() : ModContent.DustType<MutantDustCyan>(), Scale: scale / 1.5f * Main.rand.NextFloat(0.4f, 0.7f));
                    small.velocity *= velocityMult;
                    small.customData = Main.rand.NextBool() ? 1f : -1f;
                }
            }
        }

        public override Color? GetAlpha(Dust dust, Color lightColor) => Color.Lerp(lightColor, Color.White, 0.6f) with { A = 200};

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
                drawColor.A = (byte)(drawColor.A * (1 - i / 6));
                float trailScale = dust.scale * (1f - i / 8f);
                Main.spriteBatch.Draw(Texture2D.Value, trailPosition - Main.screenPosition, dust.frame, drawColor, dust.rotation, new Vector2(4f, 4f), trailScale, 0, 0f);
            }
            return base.PreDraw(dust);
        }
    }

    public class MutantDustCyan : MutantDust
    {
        public override string Texture => FargoTexture.Content.Bosses.MutantBoss.MutantDustCyan.KEY;
        public override void OnSpawn(Dust dust)
        {
            dust.noGravity = true;
            dust.frame.X = 0;
            dust.frame.Y = Main.rand.Next(3) * 10;
            dust.frame = new Rectangle(dust.frame.X, dust.frame.Y, 10, 10);
        }

        public override Color? GetAlpha(Dust dust, Color lightColor) => Color.White with { A = 150 };
    }
    //exclusively used during desp
    public class MutantSpecialDust : ModDust
    {
        public override string Texture => null;
        public override void OnSpawn(Dust dust)
        {
            dust.noGravity = true;
            int desiredVanillaDustTexture = DustID.UltraBrightTorch;
            int frameX = desiredVanillaDustTexture * 10 % 1000;
            int frameY = desiredVanillaDustTexture * 10 / 1000 * 30 + Main.rand.Next(3) * 10;
            dust.frame = new Rectangle(frameX, frameY, 8, 8);
            dust.scale = 0;
            dust.fadeIn = 1f;
        }

        public override bool Update(Dust dust)
        {
            if (dust.fadeIn > 0f)
            {
                dust.scale += 0.02f;
                dust.fadeIn -= 0.02f;
            }
            if (dust.customData != null && dust.customData is NPC mutint && mutint.Alive())
            {
                //alpha acts as our timer since dusts dont have fields
                if (dust.alpha++ >= 60)
                {
                    if (dust.alpha > 70 && dust.alpha < 75)
                        dust.velocity *= 1.05f;
                    dust.velocity = dust.velocity.RotateTowards(dust.position.SafeDirectionTo(mutint.Center).ToRotation(), 0.2f);
                }
                else //swirl
                {
                    dust.velocity = dust.velocity.RotatedBy(dust.dustIndex % 2 == 0 ? -0.07f : 0.07f);
                }

                if (dust.position.Distance(mutint.Center) < 50)
                    dust.scale *= 0.8f;

                if (dust.position.Distance(mutint.Center) < 160 && dust.alpha < 60)
                    dust.alpha = 60;

                if (dust.scale < 0.3f && dust.fadeIn <= 0)
                {
                    dust.active = false;
                }

            }

            dust.position += dust.velocity;

            return false;
        }

        public override Color? GetAlpha(Dust dust, Color lightColor) => Color.Lerp(lightColor, Color.White, 0.6f) with { A = 25 };

        public override bool PreDraw(Dust dust)
        {
            float trailLength = dust.velocity.LengthSquared();
            if (trailLength > 8f)
                trailLength = 8f;

            Color drawColor = Lighting.GetColor((int)(dust.position.X + 4) / 16, (int)(dust.position.Y + 4) / 16);
            drawColor = dust.GetAlpha(drawColor);
            drawColor *= 0.25f;
            for (int i = 0; i < trailLength; i++)
            {
                Vector2 trailPosition = dust.position - (dust.velocity / 3) * i;
                float trailScale = dust.scale * (1f - i / 8f);
                Main.spriteBatch.Draw(Texture2D.Value, trailPosition - Main.screenPosition, dust.frame, drawColor, dust.rotation, new Vector2(4f, 4f), trailScale, 0, 0f);
            }
            Main.spriteBatch.Draw(Texture2D.Value, dust.position - Main.screenPosition, dust.frame, drawColor, dust.rotation, new Vector2(4f, 4f), dust.scale, 0, 0f);
            return false;
        }
    }
}
