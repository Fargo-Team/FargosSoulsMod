using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.BrainOfCthulhu
{
    public class BrainBomb : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Eternity.Bosses.BrainOfCthulhu.BrainBomb.KEY;
        public static Asset<Texture2D> glowMask;
        public static int ExplosionRadius => 180;
        public static int ExplosionTime => 80;
        public bool Exploding => Timer >= ExplosionTime;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 3; // vertically
            if (!Main.dedServ)
                glowMask = FargoTexture.Content.Projectiles.Eternity.Bosses.BrainOfCthulhu.BrainBomb_glow.Asset;
        }
        public override void SetDefaults()
        {
            Projectile.width = 70;
            Projectile.height = 70;
            Projectile.hostile = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;

            Projectile.timeLeft = 60 * 10;
        }
        public ref float Timer => ref Projectile.ai[2];
        public override void AI()
        {
            Projectile.rotation += Projectile.velocity.Length() * 0.015f * Math.Sign(Projectile.velocity.X);
            Lighting.AddLight(Projectile.Center, TorchID.Red);

            Timer++;
            int startupTime = 40;

            Projectile.Animate(5);

            if (Timer >= startupTime)
            {
                Projectile.velocity *= 0.94f;
            }

            if (Timer == ExplosionTime)
            {
                Projectile.position = Projectile.Center;
                Projectile.width = Projectile.height = ExplosionRadius * 2;
                Projectile.Center = Projectile.position;
                Projectile.Opacity = 0f;

                SoundEngine.PlaySound(SoundID.NPCDeath19 with { Pitch = -0.5f, MaxInstances = 10 }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Item110 with { Pitch = -0.3f, MaxInstances = 10 }, Projectile.Center);

                float radius = Projectile.width;
                float intensity = 0.33f;
                Vector2 center = Projectile.Center;

                int sparkDuration = 20;
                float sparkVel = radius / sparkDuration;
                int sparkAmt = (int)(100f * intensity);
                for (int i = 0; i < sparkAmt / 3; i++)
                {
                    Vector2 vel = Main.rand.NextVector2Circular(sparkVel, sparkVel);
                    vel *= 2.5f;
                    vel = vel * 0.6f + 0.4f * sparkVel * vel.SafeNormalize(Vector2.UnitX);
                    Vector2 offset = Main.rand.NextVector2Circular(radius, radius);
                    offset /= 30;
                    SparkParticleEmitter.SpawnSparkWithBloom(new()
                    {
                        SpawnPosition = center + offset,
                        Velocity = vel,
                        DrawColor = Color.Goldenrod,
                        Scale = new(1f),
                        Lifetime = sparkDuration
                    }, Color.Red);
                }

                for (int i = 0; i < sparkAmt; i++)
                {
                    Vector2 vel = Main.rand.NextVector2Circular(sparkVel, sparkVel);
                    vel /= 1.5f;
                    Vector2 offset = Main.rand.NextVector2Circular(radius, radius);
                    offset /= 30;
                    int d = Dust.NewDust(center + offset, 0, 0, DustID.IchorTorch, vel.X, vel.Y);
                    Main.dust[d].velocity = vel;

                }

                for (int i = 0; i < sparkAmt; i++)
                {
                    Vector2 vel = Main.rand.NextVector2Circular(sparkVel, sparkVel);
                    vel /= 1.2f;
                    Vector2 offset = Main.rand.NextVector2Circular(radius, radius);
                    offset /= 30;
                    SmokeCloudParticle.EasySpawn(center + offset, vel, Color.Goldenrod, 60, 0.5f, 1f);
                }
            }
            if (Timer >= ExplosionTime + 4)
            {
                Projectile.Kill();
            }
        }
        public override bool CanHitPlayer(Player target) => Exploding;
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) //circular hitbox
        {
            int clampedX = projHitbox.Center.X - targetHitbox.Center.X;
            int clampedY = projHitbox.Center.Y - targetHitbox.Center.Y;

            if (Math.Abs(clampedX) > targetHitbox.Width / 2)
                clampedX = targetHitbox.Width / 2 * Math.Sign(clampedX);
            if (Math.Abs(clampedY) > targetHitbox.Height / 2)
                clampedY = targetHitbox.Height / 2 * Math.Sign(clampedY);

            int dX = projHitbox.Center.X - targetHitbox.Center.X - clampedX;
            int dY = projHitbox.Center.Y - targetHitbox.Center.Y - clampedY;

            return Math.Sqrt(dX * dX + dY * dY) <= Projectile.width / 2;
        }
        public override void OnKill(int timeLeft)
        {

        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            return base.OnTileCollide(oldVelocity);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Ichor, 60 * 6);
        }
        private float hazardVisualRotation;
        private float ringScale;
        public override bool PreDraw(ref Color lightColor)
        {
            if (Exploding)
            {
                return false;
            }

            Texture2D texture = Projectile.GetTexture();
            Vector2 drawPos = Projectile.GetDrawPosition();

            //draw glow ring
            if (!Main.gamePaused)
                ringScale += 0.02f;
            if (ringScale >= 1)
                ringScale = 1;

            float bloomOpacity = 0.3f;
            Texture2D bloomTexture = FargoTexture.AdditiveTextures.BloomParticle.Asset.Value;
            float bloomScale = ExplosionRadius * ringScale * 0.05f;
            Main.spriteBatch.Draw(bloomTexture, drawPos, null, Color.DarkGoldenrod with { A = 0 } * bloomOpacity, Projectile.rotation, bloomTexture.Size() * 0.5f, bloomScale, SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(bloomTexture, drawPos, null, Color.Gold with { A = 0 } * 0.4f * bloomOpacity, Projectile.rotation, bloomTexture.Size() * 0.5f, bloomScale * 0.66f, SpriteEffects.None, 0f);

            //Main.EntitySpriteDraw(ringTexture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Rectangle?(ringrect), RingColor, Projectile.rotation, ringorigin, MathHelper.Lerp(0, RingScale, ringScale) * 1.5f, SpriteEffects.None, 0);

            lightColor = Color.White;


            int sizeY = texture.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int frameY = Projectile.frame * sizeY;
            var frame = new Rectangle(0, frameY, texture.Width / 3, sizeY);

            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;


            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            Main.spriteBatch.ResetToDefault();
            Main.EntitySpriteDraw(texture, drawPos, frame, Projectile.GetAlpha(lightColor), Projectile.rotation, frame.Size() / 2, Projectile.scale, spriteEffects);
            Main.EntitySpriteDraw(glowMask.Value, drawPos, frame, Color.White, Projectile.rotation, frame.Size() / 2, Projectile.scale, spriteEffects);

            return false;
        }
    }
}
