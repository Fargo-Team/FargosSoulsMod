 
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace FargowiltasSouls.Content.Projectiles.Deathrays
{
    public class PhantasmalDeathrayWOFS : BaseDeathray
    {
        public override string Texture => FargoTexture.Content.Projectiles.Deathrays.PhantasmalDeathrayWOF.KEY;
        public PhantasmalDeathrayWOFS() : base(60) { }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override void AI()
        {
            Vector2? vector78 = null;
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            NPC npc = FargoSoulsUtil.NPCExists(Projectile.ai[1], NPCID.WallofFleshEye);
            if (npc == null)
            {
                Projectile.Kill();
                return;
            }
            else
            {
                Projectile.Center = npc.Center + (npc.width - 52) * Vector2.UnitX.RotatedBy(npc.rotation + (npc.direction > 0 ? 0 : MathHelper.Pi));
            }
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            float num801 = 0.2f;
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] >= maxTime)
            {
                Projectile.Kill();
                return;
            }
            Projectile.scale = (float)Math.Sin(Projectile.localAI[0] * 3.14159274f / maxTime) * 0.6f * num801;
            if (Projectile.scale > num801)
            {
                Projectile.scale = num801;
            }

            Projectile.velocity = (npc.rotation + (npc.direction > 0 ? 0 : MathHelper.Pi)).ToRotationVector2();
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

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
            Vector2 vector79 = Projectile.Center + Projectile.velocity * (Projectile.localAI[1] - 14f);
            for (int num809 = 0; num809 < 2; num809 = num3 + 1)
            {
                float num810 = Projectile.velocity.ToRotation() + (Main.rand.NextBool(2) ? -1f : 1f) * 1.57079637f;
                float num811 = (float)Main.rand.NextDouble() * 2f + 2f;
                Vector2 vector80 = new((float)Math.Cos((double)num810) * num811, (float)Math.Sin((double)num810) * num811);
                int num812 = Dust.NewDust(vector79, 0, 0, DustID.CopperCoin, vector80.X, vector80.Y, 0, default, 1f);
                Main.dust[num812].noGravity = true;
                Main.dust[num812].scale = 1.7f;
                num3 = num809;
            }
            if (Main.rand.NextBool(5))
            {
                Vector2 value29 = Projectile.velocity.RotatedBy(1.5707963705062866, default) * ((float)Main.rand.NextDouble() - 0.5f) * Projectile.width;
                int num813 = Dust.NewDust(vector79 + value29 - Vector2.One * 4f, 8, 8, DustID.CopperCoin, 0f, 0f, 100, default, 1.5f);
                Dust dust = Main.dust[num813];
                dust.velocity *= 0.5f;
                Main.dust[num813].velocity.Y = -Math.Abs(Main.dust[num813].velocity.Y);
            }

            if (endOpacity < 0)
            {
                endOpacity++;
            }
            if (Projectile.localAI[0] >= 45)
            {
                endOpacity = 1;
                startOpacity -= 0.3f;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Confused, 300);
        }

        public override bool? CanDamage()
        {
            return false;
        }
        private static Core.WrapperShaderData<ShaderEffect.Projectiles.MutantDeathrayTelegraph.Parameters>? Deathray;
        private float startOpacity = 1;
        private float endOpacity = -10;
        private float multOpacity = 1;
        public float WidthFunction(float x)
        {
            float width = Projectile.width * Projectile.scale;
            return width * 3;
        }
        public static Color ColorFunction(float x)
        {
            var col = Color.OrangeRed;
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
            Deathray.Parameters.color2 = new Vector4(1, 0.737f, 0.255f, 1);
            Deathray.Apply();

            List<Vector2> laserPositions = Projectile.GetLaserControlPoints(12, drawDistance);

            FargoSoulsUtil.RenderTrail(laserPositions.ToArray(), WidthFunction, ColorFunction, Projectile.Size * 0, Deathray.Shader, 100, BlendState.AlphaBlend);

            return false;
        }
    }
}