using System;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.DeviBoss
{
    public class DeviInferno : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;

        public override void SetStaticDefaults()
        {

        }
        public static int MinSize => 30;
        public static int MaxSize => 160;
        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.hostile = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60 * 8;
            //CooldownSlot = ImmunityCooldownID.Bosses;
        }
        public ref float Timer => ref Projectile.ai[0];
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
        public static Color FromDecimal(double r, double g, double b, double a) => new((int)(r * 255), (int)(g * 255), (int)(b * 255), (int)(a * 255));
        public static readonly Color darkColor = FromDecimal(0.75, 0.36, 0.08, 1);
        public static readonly Color midColor = FromDecimal(0.96, 0.60, 0.09, 1);
        public override void AI()
        {
            Timer++;

            float maxTime = WorldSavingSystem.MasochistModeReal ? 40 : 30;
            if (Timer <= maxTime)
            {
                var size = (int)MathHelper.SmoothStep(MinSize, MaxSize, Timer / maxTime);
                Projectile.position = Projectile.Center;
                Projectile.width = Projectile.height = size;
                Projectile.Center = Projectile.position;
            }

            if (Timer == maxTime)
            {
                SoundEngine.PlaySound(SoundID.Item74 with { MaxInstances = 1, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew}, Projectile.Center);

                Projectile.velocity *= 0;
            }

            int amt = 6;
            for (int i = 0; i < amt; i++)
            {
                Color fireColor = Color.Lerp(darkColor, midColor, Main.rand.NextFloat());
                FireParticle fire = new(Projectile.Center + Main.rand.NextVector2Circular(Projectile.width / 1.75f, Projectile.height / 1.75f), Main.rand.NextVector2Circular(4, 4) + Projectile.velocity, fireColor, (int)(Main.rand.Next(20, 42)), Main.rand.NextFloat(0.25f, 0.4f), invertOpacity: false);
                fire.Spawn();
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 180);
        }


        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
    }
}