using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.FrostMoon
{
    public class ElfCopterBullet : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.ExplosiveBullet);
        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.ExplosiveBullet);
            AIType = ProjectileID.ExplosiveBullet;
            Projectile.DamageType = DamageClass.Default;
            Projectile.friendly = false;
            Projectile.hostile = true;
        }

        public override void OnKill(int timeLeft)
        {
            //since AIType doesnt run the onkill
            SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
            for (int num679 = 0; num679 < 7; num679++)
            {
                int num680 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0f, 0f, 100, default(Color), 1.5f);
            }

            for (int num681 = 0; num681 < 3; num681++)
            {
                int num682 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 100, default(Color), 2.5f);
                Main.dust[num682].noGravity = true;
                Dust dust2 = Main.dust[num682];
                dust2.velocity *= 3f;
                num682 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 100, default(Color), 1.5f);
                dust2 = Main.dust[num682];
                dust2.velocity *= 2f;
            }

            int num683 = Gore.NewGore(Projectile.GetSource_FromThis(), new Vector2(Projectile.position.X - 10f, Projectile.position.Y - 10f), default(Vector2), Main.rand.Next(61, 64));
            Gore gore2 = Main.gore[num683];
            gore2.velocity *= 0.3f;
            Main.gore[num683].velocity.X += (float)Main.rand.Next(-10, 11) * 0.05f;
            Main.gore[num683].velocity.Y += (float)Main.rand.Next(-10, 11) * 0.05f;
            Projectile.localAI[1] = -1f;
            Projectile.maxPenetrate = 0;
            Projectile.Resize(80, 80);
            Projectile.Damage();
        }
    }
}