using FargowiltasSouls.Content.Bosses.MutantBoss;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.MoonLord
{
    public class MoonLordSphereRing : MutantSphereRing
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.PhantasmalSphere);
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = Main.projFrames[ProjectileID.PhantasmalSphere];
        }
        public override void PostAI()
        {
            base.PostAI();
            EModeGlobalProjectile.MoonLordTrail(Projectile);
        }
    }
}

