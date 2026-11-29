using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Particles;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Vortex
{
    public class StormDiverChargedShot : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Type] = 1;
            ProjectileID.Sets.TrailCacheLength[Type] = 70;
            ProjectileID.Sets.DrawScreenCheckFluff[Type] = 6000;
        }

        public override void SetDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 70;
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600;
            Projectile.coldDamage = true;
        }
        public int Timer = 0;
        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                //SoundEngine.PlaySound(FargosSoundRegistry.DeviIceOrb, Projectile.Center);
            }

            Timer++;
            if (Timer % 5 == 0)
            {
                int dusts = 128;
                for (int i = 0; i < dusts; i++)
                {
                    Vector2 direction = Projectile.velocity.SafeNormalize(Vector2.UnitX);
                    Vector2 perpendicular = direction.RotatedBy(MathHelper.PiOver2);

                    float angle = i * MathHelper.TwoPi / dusts;

                    Vector2 vel = direction * MathF.Cos(angle) * 0.35f
                                + perpendicular * MathF.Sin(angle);

                    vel *= 2.5f;

                    var spawnPos = Projectile.Center - direction * 30;
                    var p = new ScorchParticle(spawnPos + vel * 7, vel, GlowColor, 30, 0.5f, false);
                    p.Spawn();
                }
                
            }
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.oldPos[i] + Projectile.Size / 2 + Projectile.velocity, DustID.Vortex);
                d.scale = MathHelper.Lerp(0.3f, 1.5f, (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type]);
                d.noGravity = true;
                if (i != 1)
                    d.noLight = true;
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (projHitbox.Intersects(targetHitbox))
            {
                return true;
            }
            for (int i = 1; i < ProjectileID.Sets.TrailCacheLength[Type] * 0.5f; i++)
            {
                var hitbox = new Rectangle((int)Projectile.oldPos[i].X, (int)Projectile.oldPos[i].Y, Projectile.width, Projectile.height);
                if (hitbox.Intersects(targetHitbox))
                    return true;
            }
            return false;
        }

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 1.3f;
            float threshold = 0.1f;
            float threshold2 = 0.7f;
            if (completionRatio < threshold)
            {

                return MathHelper.SmoothStep(3.5f, baseWidth, completionRatio / 0.1f);
            }
            else if (completionRatio < threshold2)
                return baseWidth;

             completionRatio = (completionRatio - threshold2) / (1 - threshold2);
            return MathHelper.SmoothStep(baseWidth, 0f, MathF.Pow(completionRatio, 1f));
        }
        public static Color GlowColor => Color.Lerp(Color.Cyan, Color.Lime, 0.35f);
        public static Color ColorFunction(float completionRatio)
        {
            var baseColor = Color.Lerp(Color.Cyan, Color.Lime, 0.85f);
            baseColor = Color.Lerp(baseColor, Color.DarkBlue, 0.2f + completionRatio);
            float threshold = 0.3f;
            if (completionRatio < threshold)
                baseColor = Color.Lerp(Color.White, baseColor, completionRatio / threshold);
            var color = Color.Lerp(baseColor, Color.Transparent, completionRatio) * 2f;
            return color;
        }
        private static Core.WrapperShaderData<ShaderEffect.Trails.VortexShotTrail.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            Shader ??= ShaderEffect.Trails.VortexShotTrail.CreateAutoloadPass();
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;

            Shader.Apply();

            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Trails.FadedStreak.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            FargoSoulsUtil.RenderTrail(Projectile.oldPos, WidthFunction, ColorFunction, Projectile.Size / 2, Shader.Shader, 44);

            return base.PreDraw(ref lightColor);
        }
    }
}

