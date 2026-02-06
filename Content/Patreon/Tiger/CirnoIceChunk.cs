using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.Tiger
{
    public class CirnoIceChunk : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 10;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 15; 
            Projectile.penetrate = 1;
            Projectile.FargoSouls().CanSplit = false;
            Projectile.tileCollide = true;
            Projectile.alpha = 50;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.direction = Math.Sign(Projectile.velocity.X);
            if (Projectile.timeLeft < 5)
                Projectile.alpha += 41;
            else
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.IceRod, Alpha: 100, Scale: 0.8f);
                d.velocity /= 2;
                d.velocity -= Projectile.velocity / 4;
                d.noGravity = true;
            }
        }
    }
}
