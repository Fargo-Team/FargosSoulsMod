using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.SquirrelWorkshop.Enemies
{
    public class SquirrelMageStaffShot : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 14;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 11;
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
        }
        public ref float Variant => ref Projectile.ai[0];
        public ref float Distance => ref Projectile.ai[1];
        public int TorchType => ((int)Variant) switch { 0 => TorchID.Purple, 1 => TorchID.Yellow, 2 => TorchID.Blue, 3 => TorchID.Green, 4 => TorchID.Red, 5 => TorchID.Yellow, _ => TorchID.White };
        public int DustType => ((int)Variant) switch { 0 => DustID.GemAmethyst, 1 => DustID.GemTopaz, 2 => DustID.GemSapphire, 3 => DustID.GemEmerald, 4 => DustID.GemRuby, 5 => DustID.GemAmber, _ => DustID.GemDiamond };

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
        public int timer;
        public override void AI()
        {
            if (!Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
                Lighting.AddLight(Projectile.Center, TorchType);

            for (int i = 0; i < 3; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustType, Projectile.velocity.X, Projectile.velocity.Y);
                d.noGravity = true;
                d.velocity = Projectile.velocity / 3;
                d.noLightEmittence = true;

                if (d.type == DustID.GemAmber) // narcissist dipshit who thinks he doesnt have to abide by noLightEmittence fuc kyou
                {
                    d.type = DustID.GemAmethyst;
                    int desiredVanillaDustTexture = DustID.AmberBolt;
                    int frameX = desiredVanillaDustTexture * 10 % 1000;
                    int frameY = desiredVanillaDustTexture * 10 / 1000 * 30 + Main.rand.Next(3) * 10;
                    d.frame = new Rectangle(frameX, frameY, 8, 8);
                }
            }

            Projectile.rotation += Projectile.localAI[0] * MathF.Tau / 70f;

            Distance -= Projectile.velocity.Length();
            if (Distance < 50)
            {
                Projectile.velocity *= 0.9f;
                if (Projectile.velocity.Length() < 1)
                {
                    Projectile.Kill();
                }
            }

        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = true;
            return true;
        }
        public override void OnKill(int timeLeft)
        {
            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = 80;
            Projectile.Center = Projectile.position;

            Projectile.Damage();

            SoundEngine.PlaySound(SoundID.Item20, Projectile.Center);

            for (int i = 0; i < 60; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(Projectile.width / 2, Projectile.height / 2), DustType);
                d.velocity = (d.position - Projectile.Center) / 16;
                d.noGravity = true;
                d.noLightEmittence = true;

                if (d.type == DustID.GemAmber) // narcissist dipshit who thinks he doesnt have to abide by noLightEmittence fuc kyou
                {
                    d.type = DustID.GemAmethyst;
                    int desiredVanillaDustTexture = DustID.GemAmber;
                    int frameX = desiredVanillaDustTexture * 10 % 1000;
                    int frameY = desiredVanillaDustTexture * 10 / 1000 * 30 + Main.rand.Next(3) * 10;
                    d.frame = new Rectangle(frameX, frameY, 8, 8);
                }
            }

        }
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
    }
}