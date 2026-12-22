 
using Microsoft.Xna.Framework;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class ShroomiteShroom : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Accessories.Souls.ShroomiteShroom.KEY;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 13;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 45;
            Projectile.timeLeft = 80;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 20;
            Projectile.penetrate = -1;
            Projectile.ArmorPenetration = 20;
        }

        public override void OnSpawn(IEntitySource source)
        {
            Projectile.frame = Main.rand.Next(Main.projFrames[Type]);
            Projectile.ai[2] = 80;
        }

        public override void AI()
        {
            Projectile.Animate(6);
            Projectile.velocity *= 0.96f;

            Projectile.ai[0]++;
            float lifeRatio = Projectile.ai[0] / Projectile.ai[2];
            Projectile.Opacity = Utils.Remap(lifeRatio, 0f, 0.3f, 0f, 1f) * Utils.Remap(lifeRatio, 0.3f, 1f, 1f, 0f);
            Projectile.localAI[0] += Projectile.direction;
            Projectile.rotation = Projectile.whoAmI * 0.4002029f + Projectile.localAI[0] * MathHelper.TwoPi / 480f;

            if (Projectile.Opacity > 0.2f && Main.rand.NextBool(10))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GlowingMushroom);
                d.alpha = 255;
                d.noGravity = true;
            }

            //spread out from other projs
            foreach (Projectile p in Main.projectile.Where(p => p.active && p.type == Type && p.whoAmI != Projectile.whoAmI))
            {
                if (p.Center.Distance(Projectile.Center) < Projectile.width)
                {
                    Vector2 dist = p.Center - Projectile.Center;
                    if (dist == Vector2.Zero)
                    {
                        if (p.whoAmI < Projectile.whoAmI)
                        {
                            dist.X = -1f;
                            dist.Y = 1f;
                        }
                        else
                        {
                            dist.X = 1f;
                            dist.Y = -1f;
                        }
                    }

                    Vector2 vel = dist.SafeNormalize(Vector2.UnitX) * 0.005f;
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.velocity - vel, 0.6f);
                    p.velocity = Vector2.Lerp(p.velocity, p.velocity + vel, 0.6f);
                }
            }
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(255 - Projectile.alpha, 255 - Projectile.alpha, 255 - Projectile.alpha, 0);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
        public override bool? CanDamage() => Projectile.Opacity >= 0.2f ? base.CanDamage() : false;
        public override bool? CanCutTiles() => false;
    }
}
