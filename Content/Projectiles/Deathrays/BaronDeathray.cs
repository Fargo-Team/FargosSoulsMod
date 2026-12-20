using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Content.Bosses.BanishedBaron;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Deathrays
{
    public class BaronDeathray : BaseDeathray
    {
        public override string Texture => FargoTexture.Content.Projectiles.Empty.KEY;

        public BaronDeathray() : base(300, drawDistance: 3500) { }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        const int MaxLength = 2000;
        int Length = 10;
        private float startOpacity = 1;
        private float endOpacity = -10;
        public override void AI()
        {
            Vector2? vector78 = null;
            NPC baron = Main.npc[(int)Projectile.ai[0]];
            if (baron.active && baron.type == ModContent.NPCType<BanishedBaron>())
            {
                Projectile.rotation = baron.rotation + MathHelper.PiOver2;
                Projectile.velocity = baron.rotation.ToRotationVector2();
                Projectile.Center = baron.Center + (baron.width * 0.3f) * baron.rotation.ToRotationVector2();
                maxTime = Projectile.ai[2];
            }
            else
            {
                Projectile.Kill();
            }

            if (Length < MaxLength)
            {
                Length += 25;
            }
            else
                Length = MaxLength;

            float num801 = 0.5f;
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] >= maxTime)
            {
                Projectile.Kill();
                return;
            }
            Projectile.scale = (float)Math.Sin(Projectile.localAI[0] * 3.14159274f / maxTime) * 3f * num801;
            if (Projectile.scale > num801)
                Projectile.scale = num801;
            float num805 = 3f;
            float num806 = Projectile.width;
            Vector2 samplingPoint = Projectile.Center;
            if (vector78.HasValue)
            {
                samplingPoint = vector78.Value;
            }
            float[] array3 = new float[(int)num805];
            //Collision.LaserScan(samplingPoint, Projectile.velocity, num806 * Projectile.scale, 3000f, array3);
            for (int i = 0; i < array3.Length; i++)
                array3[i] = Length;
            float num807 = 0f;
            int num3;
            for (int num808 = 0; num808 < array3.Length; num808 = num3 + 1)
            {
                num807 += array3[num808];
                num3 = num808;
            }
            num807 /= num805;
            float amount = 0.5f;
            Projectile.localAI[1] = MathHelper.Lerp(Projectile.localAI[1], num807, amount);
            Vector2 vector79 = Projectile.Center + Projectile.velocity * (Projectile.localAI[1] - 14f);
            for (int num809 = 0; num809 < 1; num809 = num3 + 1)
            {
                float num810 = Projectile.velocity.ToRotation() + (Main.rand.NextBool(2) ? -1f : 1f) * 1.57079637f;
                float num811 = (float)Main.rand.NextDouble() * 2f + 2f;
                Vector2 vector80 = new((float)Math.Cos((double)num810) * num811, (float)Math.Sin((double)num810) * num811);
                int num812 = Dust.NewDust(vector79, 0, 0, DustID.GemAmethyst, vector80.X, vector80.Y, 0, default, 1f);
                Main.dust[num812].noGravity = true;
                //Main.dust[num812].scale = 1.7f;
                num3 = num809;
            }
            if (Main.rand.NextBool(5))
            {
                Vector2 value29 = Projectile.velocity.RotatedBy(1.5707963705062866, default) * ((float)Main.rand.NextDouble() - 0.5f) * Projectile.width;
                int num813 = Dust.NewDust(vector79 + value29 - Vector2.One * 4f, 8, 8, DustID.GemAmethyst, 0f, 0f, 100, default, 1f);
                Dust dust = Main.dust[num813];
                dust.noGravity = true;
                dust.velocity *= 0.5f;
                Main.dust[num813].velocity.Y = -Math.Abs(Main.dust[num813].velocity.Y);

                Projectile.position -= Projectile.velocity;

                for (int num809 = 0; num809 < 1; num809 = num3 + 1)
                {
                    float num810 = Projectile.velocity.ToRotation() + (Main.rand.NextBool(2) ? -1f : 1f) * 1.57079637f;
                    float num811 = (float)Main.rand.NextDouble() * 2f + 2f;
                    Vector2 vector80 = new((float)Math.Cos((double)num810) * num811, (float)Math.Sin((double)num810) * num811);
                    int num812 = Dust.NewDust(Projectile.Center, 0, 0, DustID.GemAmethyst, vector80.X, vector80.Y, 0, default, 1f);
                    Main.dust[num812].noGravity = true;
                    Main.dust[num812].scale = 1f;
                    num3 = num809;
                }
            }

            //DelegateMethods.v3_1 = new Vector3(0.3f, 0.65f, 0.7f);
            //Utils.PlotTileLine(Projectile.Center, Projectile.Center + Projectile.velocity * Projectile.localAI[1], (float)Projectile.width * Projectile.scale, new Utils.PerLinePoint(DelegateMethods.CastLight));
            if (endOpacity < 0)
            {
                endOpacity++;
            }
            if (Projectile.localAI[0] >= 200)
            {
                endOpacity = 1;
                startOpacity--;
            }

        }
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
        private static Core.WrapperShaderData<ShaderEffect.Trails.BaronDeathray.Parameters>? Deathray;
        public float WidthFunction(float x)
        {
            float width = Projectile.width * Projectile.scale;
            return width;
        }
        public static Color ColorFunction(float x)
        {
            var col = new Color(221, 105, 216, 255);
            return col;
        }
        public void DrawFunc(Projectile p)
        {
            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Noise.TurbulentNoise.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            Deathray ??= ShaderEffect.Trails.BaronDeathray.CreateAutoloadPass();
            Deathray.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            Deathray.Parameters.mainColor = new Vector4(1, 0.655f, 0.82f, 1);
            Deathray.Parameters.opacity1 = startOpacity;
            Deathray.Parameters.opacity2 = endOpacity;

            Deathray.Apply();

            Vector2 laserStart = Projectile.Center;
            Vector2 laserEnd = laserStart + Projectile.velocity.SafeNormalize(Vector2.Zero) * Length;

            List<Vector2> controlPoints = [];
            for (int i = 0; i < 12; i++)
                controlPoints.Add(Vector2.Lerp(laserStart, laserEnd, i / (float)(12 - 1f)));

            FargoSoulsUtil.RenderTrail(controlPoints.ToArray(), WidthFunction, ColorFunction, Vector2.Zero, Deathray.Shader, 10, BlendState.AlphaBlend);
        }

        public override void Load()
        {
            DrawAtLayerSystem.OnAfterNPCs += StartSpriteBatchDrawFunc;
        }

        private static void StartSpriteBatchDrawFunc()
        {
            foreach (var p in Main.ActiveProjectiles)
            {
                if (p.ModProjectile is BaronDeathray mproj)
                {
                    Main.spriteBatch.Begin();
                    mproj.DrawFunc(p);
                    Main.spriteBatch.End();
                }
            }
        }
    }
}