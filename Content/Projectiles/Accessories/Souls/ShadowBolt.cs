using System;
using FargowiltasSouls.Content.Buffs.Souls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class ShadowBolt : ModProjectile
    {
        
        public override string Texture => FargoTexture.Content.Projectiles.Accessories.Souls.ShadowBolt.KEY;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;
            ProjectileID.Sets.TrailCacheLength[Type] = 7;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 6;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
            AIType = ProjectileID.Bullet;
            Projectile.scale = 0;

            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;
        }
        public ref float TravelTime => ref Projectile.ai[0];
        public ref float Side => ref Projectile.ai[1];
        public int Timer;
        public Vector2 BaseVelocity = Vector2.Zero;
        public override void AI()
        {
            Projectile.spriteDirection = Projectile.direction = Math.Sign(Projectile.velocity.X);
            if (Projectile.direction < 0) Projectile.rotation = (float)Math.Atan2(0f - Projectile.velocity.Y, 0f - Projectile.velocity.X);
            else Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X);

            Projectile.Animate(1);

            if (BaseVelocity == Vector2.Zero)
                BaseVelocity = Projectile.velocity.SafeNormalize(Vector2.Zero) * Projectile.ai[2];

            Projectile.velocity = BaseVelocity + BaseVelocity.RotatedBy(MathHelper.PiOver2 * Side) * MathF.Cos(MathHelper.Pi * Timer / TravelTime) * 0.5f;
           

            if (Timer++ >= TravelTime)
            {
                Projectile.Kill();
            }

            if (Timer <= 4)
                Projectile.scale = MathHelper.Lerp(0f, 1f, Timer / 4f);

            if (Timer > 3)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, Alpha: 100);
                d.noGravity = true;
                d.velocity *= 2;
                d.velocity -= Projectile.velocity * 0.4f;
            }
        }

        public override void OnKill(int timeleft)
        {
            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = 120;
            Projectile.Center = Projectile.position;

            if (Projectile.owner == Main.myPlayer)
                Projectile.Damage();

            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            SoundEngine.PlaySound(SoundID.Item104, Projectile.Center);

            int max = 25;
            for (int i = 0; i < max; i++)
            {
                if (i % 6 != 0)
                {
                    Dust s = Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, Scale: 2f + Main.rand.NextFloat() * 0.5f);
                    s.velocity = (Vector2.UnitY.RotatedBy(MathHelper.TwoPi / max * i) * Projectile.width / Main.rand.NextFloat(8f, 12f)).RotatedBy(Projectile.rotation);
                    s.noGravity = true;
                    s.fadeIn = 1.5f + Main.rand.NextFloat() * 0.5f;
                }

                if (i % 5 == 0)
                {
                    Dust r = Dust.NewDustPerfect(Projectile.Center, DustID.FireworksRGB, newColor: Color.PaleVioletRed, Scale: 1f - Main.rand.NextFloat() * 0.3f);
                    r.velocity = (Vector2.UnitY.RotatedBy(MathHelper.TwoPi / max * i) * Projectile.width / Main.rand.NextFloat(12f, 16f)).RotatedBy(Projectile.rotation);
                    r.velocity.Y -= 1.5f;
                    r.fadeIn = 1f + Main.rand.NextFloat() * 0.3f;
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<ShadowAmplifyBuff>(), 60 * 8);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;

        private static Core.WrapperShaderData<ShaderEffect.Trails.BlobTrail.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            /*Shader ??= ShaderEffect.Trails.BlobTrail.CreateAutoloadPass();
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;

            Shader.Apply();

            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Trails.FadedThinGlowStreak.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            FargoSoulsUtil.RenderTrail(Projectile.oldPos, WidthFunction, ColorFunction, Projectile.Size / 2, Shader.Shader, 44);*/

            Texture2D t = TextureAssets.Projectile[Type].Value;
            Rectangle frame = Projectile.GetDefaultFrame();
            SpriteEffects dir = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i++)
            {
                Color c = Color.Lerp(Color.Purple, Color.DarkRed, (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type]) * 0.75f * 0.5f * Projectile.Opacity;
                c *= (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type];
                float scale = Projectile.scale * (ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type] * 1.2f;
                SpriteEffects olddir = Projectile.oldSpriteDirection[i] > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                Main.EntitySpriteDraw(t, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), frame, c, Projectile.oldRot[i], frame.Size() / 2, scale, olddir);
            }

            Main.EntitySpriteDraw(t, Projectile.GetDrawPosition(), frame, Projectile.GetAlpha(lightColor), Projectile.rotation, frame.Size() / 2, Projectile.scale, dir);
            return false;
        }
        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 1.2f;
            return MathHelper.SmoothStep(baseWidth, 3.5f, completionRatio);
        }

        public static Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(new(120, 85, 160), Color.Transparent, completionRatio) * 0.7f;
        }
    }
}