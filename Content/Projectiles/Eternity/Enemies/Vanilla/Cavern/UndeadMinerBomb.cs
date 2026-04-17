using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Bosses.BanishedBaron;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern
{
    public class UndeadMinerBomb : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.BombSkeletronPrime);
        public static int ExplosionRadius => 120;
        public static int ExplosionTime = 150;
        public bool Exploding => Timer >= ExplosionTime;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = Main.projFrames[ProjectileID.BombSkeletronPrime];
        }
        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.hostile = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;

            Projectile.timeLeft = 60 * 10;
        }
        public ref float Timer => ref Projectile.ai[2];
        public override void AI()
        {
            Projectile.rotation += Projectile.velocity.Length() * 0.015f * Math.Sign(Projectile.velocity.X);
            Lighting.AddLight(Projectile.Center, TorchID.Red);

            Timer++;
            int startupTime = 40;

            if (Projectile.frameCounter > 5)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
                if (Projectile.frame >= Main.projFrames[Type])
                {
                    Projectile.frame = 0;
                }
            }

            if (Timer == ExplosionTime - 5 || Timer == ExplosionTime - 10)
            {
                SoundEngine.PlaySound(BaronNuke.Beep, Projectile.Center);
            }

            if (Timer < startupTime)
            {
                foreach (Player p in Main.ActivePlayers)
                {
                    if (p.DistanceSQ(Projectile.Center) < ExplosionRadius * ExplosionRadius * 0.75f)
                    {
                        Timer = startupTime;
                    }
                }
            }
            else if (Timer >= startupTime)
            {
                Projectile.velocity *= 0.94f;
            }

            if (Timer == ExplosionTime)
            {
                Projectile.position = Projectile.Center;
                Projectile.width = Projectile.height = ExplosionRadius * 2;
                Projectile.Center = Projectile.position;
                Projectile.Opacity = 0f;

                SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
                BaronNuke.ExplosionVisual(Projectile.Center, Projectile.width, Projectile.GetSource_FromThis(), 0.33f);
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
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X * 0.5f;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y * 0.5f;
            return false;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 120);
        }
        private float hazardVisualRotation;
        private float ringScale;
        public override bool PreDraw(ref Color lightColor)
        {
            if (Exploding)
            {
                return false;
            }

            //draw glow ring
            float modifier = 0.1f;
            Color RingColor = Color.Lerp(Color.Orange, Color.Red, modifier);
            Texture2D ringTexture = FargoAssets.GetTexture2D("Content/Projectiles", "GlowRingHollow").Value;
            float RingScale = Projectile.scale * ExplosionRadius * 2 / ringTexture.Height;
            Rectangle ringrect = new(0, 0, ringTexture.Width, ringTexture.Height);
            Vector2 ringorigin = ringrect.Size() / 2f;
            RingColor *= modifier;
            if (!Main.gamePaused)
                ringScale += 0.04f;
            if (ringScale >= 1)
                ringScale = 1;

            Main.EntitySpriteDraw(ringTexture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Rectangle?(ringrect), RingColor, Projectile.rotation, ringorigin, MathHelper.Lerp(0, RingScale, ringScale), SpriteEffects.None, 0);

            if (!Main.gamePaused)
                hazardVisualRotation += 0.04f;
            Texture2D hazardCircle = FargoAssets.GetTexture2D("Content/Projectiles", "HazardCircle").Value;
            float hazardScale = Projectile.scale * ExplosionRadius * 2 / hazardCircle.Height;
            Main.EntitySpriteDraw(hazardCircle, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Rectangle?(ringrect), RingColor, hazardVisualRotation, ringorigin, MathHelper.Lerp(0, hazardScale, ringScale), SpriteEffects.None, 0);

            lightColor = Color.White;
            return base.PreDraw(ref lightColor);
        }
    }
}
