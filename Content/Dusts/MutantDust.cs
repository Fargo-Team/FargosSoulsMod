using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Dusts
{
    public class MutantDust : ModDust
    {
        public override string Texture => null;
        public override void OnSpawn(Dust dust)
        {
            dust.noGravity = true;
            int desiredVanillaDustTexture = FargoSoulsUtil.AprilFools ? DustID.SolarFlare : DustID.UltraBrightTorch;
            int frameX = desiredVanillaDustTexture * 10 % 1000;
            int frameY = desiredVanillaDustTexture * 10 / 1000 * 30 + Main.rand.Next(3) * 10;
            dust.frame = new Rectangle(frameX, frameY, 8, 8);
        }

        public override bool Update(Dust dust)
        {
            if (dust.customData != null && dust.customData is float dir)
                dust.velocity = dust.velocity.RotatedBy(dir / 10);
            return true;
        }

        public override bool MidUpdate(Dust dust)
        {
            return base.MidUpdate(dust);
        }

        //helper functions for spawning this dust rather than copy pasting the same code in 800 projectiles
        //i hate you mutant
        public static void ExplosionDust(int loops, Vector2 position, int width, int height, float scale = 1f, float velocityMult = 10f, bool secondLoop = true)
        {
            for (int i = 0; i < loops; i++)
            {
                Dust big = Dust.NewDustDirect(position, width, height, ModContent.DustType<MutantDust>(), Scale: scale * Main.rand.NextFloat(0.8f, 1.2f));
                big.velocity *= velocityMult;
                big.customData = Main.rand.NextBool() ? 1f : -1f;

                if (secondLoop)
                {
                    Dust small = Dust.NewDustDirect(position, width, height, ModContent.DustType<MutantDust>(), Scale: scale / 1.5f * Main.rand.NextFloat(0.8f, 1.2f));
                    small.velocity *= velocityMult;
                    small.customData = Main.rand.NextBool() ? 1f : -1f;
                }
            }
        }

        public static void PassiveDust(int loops, Vector2 position, int width, int height, int scale = 1)
        {

        }

        public override Color? GetAlpha(Dust dust, Color lightColor) => Color.Lerp(lightColor, Color.White, 0.6f) with {A = 25};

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
                Main.spriteBatch.Draw(Texture2D.Value, trailPosition - Main.screenPosition, dust.frame, drawColor, dust.rotation, new Vector2(4f, 4f), trailScale, 0, 0f);
            }
            return base.PreDraw(dust);
        }
    }
}
