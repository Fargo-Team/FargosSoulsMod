using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class EridanusFist : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.Minions.EridanusFist.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 11;
            ProjectileID.Sets.MinionShot[Type] = true;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.alpha = 0;
            Projectile.timeLeft = 60;
            Projectile.extraUpdates = 1;
            Projectile.scale = 1.25f;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        { 
            if (++Projectile.ai[0] == 1)
            {
                Projectile.frame = Main.rand.Next(Main.projFrames[Type]);
                SoundEngine.PlaySound(SoundID.DD2_FlameburstTowerShot with { Pitch = 0.5f, MaxInstances = 3, Volume = 0.5f}, Projectile.Center);
            }

            Projectile.direction = Projectile.spriteDirection = Math.Sign(Projectile.velocity.X);
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (Projectile.spriteDirection < 0)
                Projectile.rotation += (float)Math.PI;

            if (Projectile.ai[0] >= 10)
                Projectile.velocity *= 0.9f;

            if (Projectile.IsFinalExtraUpdate())
                Projectile.Animate(2);

            if (Projectile.timeLeft < 15)
                Projectile.scale = MathHelper.Lerp(0f, ContentSamples.ProjectilesByType[Type].scale, Projectile.timeLeft / 15f);

            if (Projectile.ai[0] < 25)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(Projectile.width / 10, Projectile.height / 10), DustID.SolarFlare, -Projectile.velocity * 0.2f, Scale: 0.8f);
                d.noGravity = true;
                d.velocity = d.velocity.RotatedByRandom(0.5f);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;
    }
}