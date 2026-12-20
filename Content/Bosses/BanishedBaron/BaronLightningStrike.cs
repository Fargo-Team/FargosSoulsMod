using FargowiltasSouls.Common.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Map;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.BanishedBaron
{
    public class BaronLightningStrike : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 800;
        }
        public override string Texture => FargoTexture.Content.Projectiles.Empty.KEY;
        public override void SetDefaults()
        {
            Projectile.damage = 0;
            Projectile.hostile = false;

            Projectile.hide = true;
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCs.Add(index);
        }

        public static float maxTime => 35;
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

            Projectile.Opacity = 1f - Projectile.localAI[0] / maxTime;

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
            Projectile.position -= Projectile.velocity;
        }
        public static float WidthFunction(float _) => 12f;
        public static Color ColorFunction(float _) => Color.Pink;
        private ref float Length => ref Projectile.ai[2];
        public List<Vector2> points;
        private static Core.WrapperShaderData<ShaderEffect.Projectiles.GenericDeathray.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            if (points == null)
            {
                points = [];

                Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.Zero);
                Vector2 finish = Projectile.Center + dir * Length;
                Vector2 start = Projectile.Center;
                Vector2 perpendicular = dir.RotatedBy(MathHelper.PiOver2);

                points.Add(start);

                int segments = Math.Max((int)(Length / 10f), 4);
                float offset = 45f;

                for (int i = 1; i < segments; i++)
                {
                    float progress = (float)i / segments;

                    Vector2 point = Vector2.Lerp(start, finish, progress);
                    float offx = Easing.InOutSine(progress * 2);
                    offx = MathF.Pow(offx, 0.5f);
                    float off = offset * offx;
                    point += perpendicular * Main.rand.NextFloat(-1, 1) * off;

                    points.Add(point);
                }

                points.Add(finish);
            }

            Shader ??= ShaderEffect.Projectiles.GenericDeathray.CreateAutoloadPass();

            Main.graphics.GraphicsDevice.Textures[1] = TextureAssets.MagicPixel.Value;

            Shader.Parameters.mainColor = ColorFunction(0).ToVector3();
            Shader.Parameters.stretchAmount = 4;
            Shader.Parameters.scrollSpeed = 1f;
            Shader.Parameters.uColorFadeScaler = Projectile.Opacity;
            Shader.Parameters.useFadeIn = false;

            Shader.Apply();

            FargoSoulsUtil.RenderTrail(points.ToArray(), WidthFunction, ColorFunction, Vector2.Zero, Shader.Shader, 0, BlendState.Additive);
            return false;
        }
    }
}
