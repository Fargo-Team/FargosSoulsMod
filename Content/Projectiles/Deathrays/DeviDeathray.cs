
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Deathrays
{
    public class DeviDeathray : BaseDeathray
    {
        const int MaxLength = 3000;
        int Length = 10;

        public override string Texture => FargoTexture.Content.Projectiles.Deathrays.DeviDeathray.KEY;


        public DeviDeathray() : base(60, drawDistance: 3500) { }

        public override void SetStaticDefaults()
        {
            A_SourceNPCGlobalProjectile.SourceNPCSync[Type] = true;
            base.SetStaticDefaults();
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            CooldownSlot = ImmunityCooldownID.Bosses;
        }
        public override void AI()
        {
            Vector2? vector78 = null;
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            if (Length < MaxLength)
            {
                if (ModeHandler.MasochistMode && Main.getGoodWorld)
                    Length += 100;
                else
                    Length += 50;
            }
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
            float num804 = Projectile.velocity.ToRotation();
            num804 += Projectile.ai[0];
            Projectile.rotation = num804 - 1.57079637f;
            Projectile.velocity = num804.ToRotationVector2();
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
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<HexedBuff>(), 120);
            if (Projectile.GetSourceNPC() != null)
                target.FargoSouls().HexedInflictor = Projectile.GetSourceNPC().whoAmI;
        }

        public float WidthFunction(float p)
        {
            var width = Projectile.width * Projectile.scale;
            float i = 0.05f;
            if (p < i)
                width *= MathF.Pow(p / i, 0.25f);

            return width;

        }

        public Color ColorFunction(float _)
        {
            var color = Color.Lerp(Color.LightPink, Color.Red, 0.8f) * 2f;
            return color;
        }

        private static Core.WrapperShaderData<ShaderEffect.Projectiles.GenericDeathray.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            Shader ??= ShaderEffect.Projectiles.GenericDeathray.CreateAutoloadPass();

            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Trails.FadedThinGlowStreak.Asset.Value;
            float spd = 1f - Length / MaxLength;
            Shader.Parameters.mainColor = new Color(240, 220, 240, 0).ToVector3();
            Shader.Parameters.stretchAmount = 4;
            Shader.Parameters.scrollSpeed = 1f + spd;
            Shader.Parameters.uColorFadeScaler = 1f;
            Shader.Parameters.useFadeIn = false;
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;

            Shader.Apply();

            Vector2 laserStart = Projectile.Center;
            Vector2 laserEnd = laserStart + Projectile.velocity.SafeNormalize(Vector2.Zero) * Length;

            List<Vector2> controlPoints = [];
            for (int i = 0; i < 6; i++)
                controlPoints.Add(Vector2.Lerp(laserStart, laserEnd, i / (float)(6 - 1f)));

            FargoSoulsUtil.RenderTrail(controlPoints.ToArray(), WidthFunction, ColorFunction, Vector2.Zero, Shader.Shader, 0, BlendState.AlphaBlend);

            return false;
        }
    }
}