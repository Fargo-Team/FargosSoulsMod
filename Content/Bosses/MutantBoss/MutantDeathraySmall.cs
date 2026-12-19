using FargowiltasSouls.Content.Projectiles.Deathrays;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.MutantBoss
{
    public class MutantDeathraySmall : BaseDeathray
    {
        public override string Texture => FargoTexture.Content.Projectiles.Empty.KEY;
        public MutantDeathraySmall() : base(30) { }
        public override bool? CanDamage()
        {
            return false;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();
        }
        public override void AI()
        {
            Projectile Mark = Main.projectile[FargoSoulsUtil.GetProjectileByIdentity(Projectile.owner, (int)Projectile.ai[2], ModContent.ProjectileType<MutantMark1>())];
            if(Mark.active)
                Projectile.Center = Mark.Center;

            Vector2? vector78 = null;
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }

            if (!ModeHandler.MasochistMode)
            {
                if (startOpacity > -9)
                    startOpacity -= 0.05f;
                if (endOpacity < 10)
                    endOpacity += 0.05f;
                multOpacity = endOpacity;

                float scaleThresh = 0.45f;
                Projectile.scale = (float)Math.Sin(Projectile.localAI[0] * 3.14159274f / maxTime + 25) * scaleThresh;
                if (Projectile.scale > scaleThresh)
                {
                    Projectile.scale = scaleThresh;
                }

            }
            else if (ModeHandler.MasochistMode)
            {
                startOpacity = -1f;
                endOpacity = 50f;
                multOpacity = -0.3f;

                if (Projectile.localAI[0] >= maxTime / 1.4f)
                {
                    Projectile.scale -= 0.1f;
                }
                else
                {
                    Projectile.scale = 0.45f;
                }
            }

            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] >= maxTime)
            {
                Projectile.Kill();
                return;
            }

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
                array3[i] = 3000f;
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

            Projectile.position -= Projectile.velocity;
            Projectile.rotation = Projectile.velocity.ToRotation() - 1.57079637f;
        }
        private static Core.WrapperShaderData<ShaderEffect.Projectiles.MutantDeathrayTelegraph.Parameters>? Deathray;
        private float startOpacity = 1;
        private float endOpacity = 0;
        private float multOpacity;
        public float WidthFunction(float x)
        {
            float width = Projectile.width * Projectile.scale;
            float s = 0.01f;
            if (x < s)
                return MathHelper.SmoothStep(width * 0.1f, width, x / s);
            return width;
        }
        public static Color ColorFunction(float x)
        {
            var col = Color.DarkCyan;
            col.A = 255;
            return col;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Noise.WavyNoise.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            Deathray ??= ShaderEffect.Projectiles.MutantDeathrayTelegraph.CreateAutoloadPass();
            Deathray.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            Deathray.Parameters.laserDirection = Projectile.velocity;
            Deathray.Parameters.screenPosition = Main.screenPosition;
            Deathray.Parameters.opacity1 = startOpacity;
            Deathray.Parameters.opacity2 = endOpacity;
            Deathray.Parameters.opacity3 = multOpacity;
            Deathray.Parameters.color2 = new Vector4(0.784f, 0.98f, 1, 1);
            Deathray.Apply();

            Vector2 laserStart = Projectile.Center;
            Vector2 laserEnd = laserStart + Projectile.velocity.SafeNormalize(Vector2.Zero) * drawDistance;

            List<Vector2> controlPoints = [];
            for (int i = 0; i < 12; i++)
                controlPoints.Add(Vector2.Lerp(laserStart, laserEnd, i / (float)(12 - 1f)));

            FargoSoulsUtil.RenderTrail(controlPoints.ToArray(), WidthFunction, ColorFunction, Projectile.Size * 0, Deathray.Shader, 10, BlendState.AlphaBlend);

            return false;
        }
    }
}