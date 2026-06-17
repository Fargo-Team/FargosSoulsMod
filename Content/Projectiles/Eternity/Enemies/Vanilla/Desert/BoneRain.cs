using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Desert
{
    public class BoneRain : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Bosses/CursedCoffin", "CoffinRandomStuff");
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            Main.projFrames[Type] = 11;
        }
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 28;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 60 * 6;
        }

        public override void AI()
        {
            ref float windDir = ref Projectile.ai[2];
            int maxTimeLeft = ContentSamples.ProjectilesByType[Type].timeLeft;

            if (Projectile.timeLeft == maxTimeLeft)
            {
                Projectile.frame = Main.rand.Next(8, 11);
                Projectile.direction = Main.rand.NextBool() ? 1 : -1;
                Projectile.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
                windDir = Math.Sign(Main.windSpeedCurrent); //set on spawn so you cant get bullshitted by wind dir changing mid projectile life
            }

            if (Projectile.ai[1] == 0)
            {
                if (Projectile.velocity.Y < 10)
                    Projectile.velocity.Y += 0.1f;
                Projectile.ai[0] += Main.rand.NextFloat(0.5f, 1.5f);
                float speedLerp = MathHelper.Lerp(20f, 3f, Math.Min(Projectile.ai[0], 90) / 90f);
                Projectile.velocity.X = windDir * speedLerp;
                Projectile.rotation += Projectile.velocity.Y / 30 * windDir;
            }
            else Projectile.velocity = Vector2.Zero;

            if (Projectile.timeLeft <= 60)
            {
                Projectile.Opacity = MathHelper.Lerp(0f, 1f, Projectile.timeLeft / 60f);

                if (Sandstorm.ShouldSandstormDustPersist())
                {
                    Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height / 2, DustID.Sandstorm, Scale: 0.9f);
                    float vel = windDir * MathHelper.Lerp(0.9f, 1f, Math.Abs(Main.windSpeedCurrent));
                    dust.velocity.Y = 2f + Main.rand.NextFloat() * 0.2f;
                    dust.velocity.Y *= 0.35f;
                    dust.velocity.X = vel * 5f + Main.rand.NextFloat() * 1f;
                    dust.velocity.X += vel * 20f;
                    dust.fadeIn += 0.5f * 0.2f;
                    dust.velocity *= 1f + 0.25f * 0.5f;
                    dust.color = Main.LocalPlayer.ZoneHallow ? new(213, 196, 197, 180) : Main.LocalPlayer.ZoneCrimson ? new(135, 43, 34, 180) : Main.LocalPlayer.ZoneCorrupt ? new(103, 98, 122, 180) : new(200, 160, 20, 180);
                }
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.position += oldVelocity;
            Projectile.ai[1] = 1;
            Projectile.damage = 0;
            if (Projectile.timeLeft > 60)
                Projectile.timeLeft = 60;
            SoundEngine.PlaySound(SoundID.DD2_SkeletonHurt with { Pitch = 0.5f, MaxInstances = 3 }, Projectile.Center);
            Projectile.tileCollide = false;
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.ProjectileWithTrailDraw(Projectile, lightColor * 0.5f);
            FargoSoulsUtil.ProjectileWithGlowDraw(Projectile, lightColor, Color.SandyBrown * Projectile.Opacity, 2);
            return false;
        }
    }
}
