using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Armor
{
    public class BrambleSlash : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public override void SetDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            AIType = ProjectileID.Bullet;
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 3;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 20;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = true;
        }
        public override void AI()
        {

            Projectile.Animate(5);

            if (Projectile.ai[1] == 0)
            {
                Projectile.frame = Main.rand.Next(Main.projFrames[Projectile.type]);
                Projectile.ai[1] = 1;
            }

            Projectile.velocity *= 0.9f;

            if (Projectile.velocity != Vector2.Zero)
                Projectile.rotation = Projectile.velocity.ToRotation();

            if (Main.rand.NextBool(3))
            {
                Dust l = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.JungleGrass, Alpha: Math.Max(Projectile.alpha, 100), Scale: 0.8f);
                l.noGravity = true;
                l.velocity = Projectile.velocity * 0.5f;
            }

            if (++Projectile.ai[2] > 20)
            {
                Projectile.Opacity -= 1f / 8;
                if (Projectile.Opacity < 0.2f)
                    Projectile.Kill();
            }
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.ai[2] < 20)
                Projectile.ai[2] = 20;
            Projectile.velocity = Projectile.oldVelocity * 0.33f;
            Projectile.tileCollide = false;
            return false;
        }
        public override void OnKill(int timeLeft)
        {
            for (int d = 0; d < 0; d++)
            {
                Dust l = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GrassBlades, Alpha: 100, Scale: 0.8f);
                l.noGravity = true;
                l.velocity += Projectile.velocity * 0.5f;
            }
        }
        public override bool? CanCutTiles() => Projectile.damage == 0 ? false : null;
        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.ProjectileWithTrailDraw(Projectile, lightColor, additiveTrail: true, alsoAdditiveMainSprite: false);
            return false;
        }
    }
}
