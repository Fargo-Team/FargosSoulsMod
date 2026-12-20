using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.Projectiles.Weapons.FinalUpgrades
{
    public class PhantasmalSphere2 : PhantasmalSphere
    {
        public override string Texture => "Terraria/Images/Projectile_454";

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.timeLeft = 90;
            Projectile.penetrate = -1;
        }

        public override void AI()
        {
            Projectile.hide = false;

            if (++Projectile.localAI[0] == 20)
            {
                NPC n = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPC(Projectile.Center, 1500));
                if (n == null)
                {
                    Projectile.Kill();
                }
                else
                {
                    Projectile.velocity = Projectile.SafeDirectionTo(n.Center + n.velocity * Main.rand.NextFloat(60)) * 32f;
                }
            }

            if (Projectile.alpha > 0)
            {
                Projectile.alpha -= 20;
                if (Projectile.alpha < 0)
                    Projectile.alpha = 0;
            }
            Projectile.scale = 1f - Projectile.alpha / 255f;
            if (++Projectile.frameCounter >= 6)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame > 1)
                    Projectile.frame = 0;
            }
        }
    }
}