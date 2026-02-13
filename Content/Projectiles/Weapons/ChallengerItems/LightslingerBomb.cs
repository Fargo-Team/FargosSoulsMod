using System;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems
{

    public class LightslingerBomb : ModProjectile, IPixelatedPrimitiveRenderer
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Bosses/Lifelight", "LifeNuke");
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 12;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 60;

            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override void AI()
        {
            if (Projectile.ai[0] == 0)
            {
                for (int i = 0; i < 18; i++)
                {
                    Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.FireworkFountain_Pink);
                    d.velocity = Projectile.velocity * Main.rand.NextFloat(0.1f, 0.2f);
                }
                Projectile.ai[0] = 1;
            }

            if (Projectile.timeLeft < 20)
            {
                float interpolant = 1f - (Projectile.timeLeft / 20f);
                Projectile.position -= Projectile.velocity * interpolant;
                Projectile.scale = MathHelper.Lerp(Projectile.scale, 3f, 0.1f);
                Projectile.Opacity = MathHelper.Lerp(Projectile.Opacity, 1f, 0.1f);
                Projectile.rotation += 0.05f * Projectile.direction;
            }
            else Projectile.rotation += Projectile.velocity.Length() * 0.025f * Math.Sign(Projectile.velocity.X);
        }

        public override bool? CanDamage() => Projectile.numHits == 0 ? base.CanDamage() : false;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.velocity *= 0.6f;
            if (Projectile.timeLeft > 20)
                Projectile.timeLeft = 20;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(FargosSoundRegistry.LifelightRuneSound, Projectile.Center);

            Projectile.Resize(200, 200);
            Projectile.ResetLocalNPCHitImmunity();
            Projectile.numHits = 0;
            Projectile.Damage();

            for (int j = 0; j < 32; j++)
            {
                Vector2 offset = Main.rand.NextVector2Circular(Projectile.width / 2, Projectile.height / 2);
                Particle p = new SmallSparkle(Projectile.Center + offset, Main.rand.NextVector2Circular(0.2f, 0.2f), Color.DeepPink, Main.rand.NextFloat(0.8f, 1.2f), Main.rand.Next(20, 80));
                p.Spawn();
            }

            for (int j = 1; j <= 3; j++)
            {
                int amount = 16;
                int rotationDirection = Main.rand.NextBool() ? -1 : 1;
                for (int i = 0; i < amount; i++)
                {
                    double rad = Math.PI / (amount / 2) * i;
                    Vector2 vector = 4 * j * Vector2.UnitX.RotatedBy(rad);

                    if (FargoSoulsUtil.HostCheck)
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vector, ModContent.ProjectileType<LightslingerShot>(), Projectile.damage / 4, Projectile.knockBack / 3, Main.myPlayer, 1, rotationDirection);
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            SpriteEffects effects = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            /*Main.spriteBatch.UseBlendState(BlendState.Additive);
            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
            {
                Color color27 = Color.HotPink * Projectile.Opacity * 0.5f;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Main.EntitySpriteDraw(texture2D13, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, Projectile.scale, effects, 0);
            }
            Main.spriteBatch.ResetToDefault();*/


            Vector2 pos = Projectile.Center;
            if (Projectile.timeLeft < 20)
            {
                float interpolant = 1f - (Projectile.timeLeft / 20f);
                pos += Main.rand.NextVector2Circular(10, 10) * interpolant;
            }

            FargoSoulsUtil.GenericProjectileDraw(Projectile, Color.White, drawPos: pos);

            return false;
        }

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 1.6f;
            return MathHelper.SmoothStep(baseWidth, 3.5f, completionRatio);
        }

        public Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(Color.DeepPink, Color.Pink, completionRatio) * 0.4f;
        }
        public void RenderPixelatedPrimitives(SpriteBatch spriteBatch)
        {
            ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.BlobTrail");
            FargoSoulsUtil.SetTexture1(FargoAssets.HardEdgeRing.Value);
            PrimitiveRenderer.RenderTrail(Projectile.oldPos, new(WidthFunction, ColorFunction, _ => Projectile.Size * 0.5f, Pixelate: true, Shader: shader), 44);
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 100) * Projectile.Opacity;
    }
}
