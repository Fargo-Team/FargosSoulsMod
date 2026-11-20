using FargowiltasSouls.Content.Bosses.Champions.Terra;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.Bosses.Champions.Cosmos
{
    public class CosmosLightningOrb : TerraLightningOrb
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.MagnetSphereBall);
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.projFrames[Type] = Main.projFrames[ProjectileID.MagnetSphereBall];

        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.timeLeft = 600;
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.scale = 1.3f;
        }

        public override bool? CanDamage()
        {
            return Projectile.alpha == 0;
        }

        public override void AI()
        {
            if (Projectile.timeLeft > 30)
            {
                Projectile.alpha -= 10;
                if (Projectile.alpha < 0)
                    Projectile.alpha = 0;
            }
            else
            {
                Projectile.alpha += 10;
                if (Projectile.alpha > 255)
                {
                    Projectile.alpha = 255;
                    Projectile.Kill();
                }
            }

            if (++Projectile.localAI[1] > 120 && Projectile.localAI[1] < 240)
                Projectile.velocity *= 1.05f;

            Lighting.AddLight(Projectile.Center, 0.4f, 0.85f, 0.9f);
            Projectile.frameCounter++;
            if (Projectile.frameCounter > 3)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
                if (Projectile.frame > 3)
                    Projectile.frame = 0;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Electrified, 360);
            //if (WorldSavingSystem.MasochistMode) target.AddBuff(ModContent.BuffType<LightningRod>(), 360);
        }
    }
}