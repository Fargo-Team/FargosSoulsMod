using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Misc
{
    public class BurstingBulbCloud : ModProjectile
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.AdditiveTextures.Smoke.KEY;
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 30;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Magic;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            
            return false;
        }
        
        public override void AI()
        {
            float size = 150;

            SmokeCloudParticle.EasySpawn(Projectile.Center + Main.rand.NextVector2Circular(size, size), Main.rand.NextVector2Circular(2, 2), new Color(169, 7, 240), 60, 1, 1);

            foreach (NPC n in Main.ActiveNPCs)
            {
                if (n.Hostile() && n.Distance(Projectile.Center) < size)
                {
                    n.AddBuff(BuffID.Venom, 30);
                }
            }

            base.AI();
        }
    }
}
