using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.Tiger
{
    public class DaiyoLeaf : ModProjectile
    {
        public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.Leaf}";

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            ProjectileID.Sets.MinionShot[Type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.Leaf);
            Projectile.DamageType = DamageClass.Summon;
            Projectile.tileCollide = false;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Grass, Projectile.position);

            for (int num505 = 0; num505 < 5; num505++)
            {
                Dust d = Dust.NewDustDirect(new Vector2(Projectile.position.X, Projectile.position.Y), Projectile.width, Projectile.height, DustID.JunglePlants, Alpha: 100);
                d.velocity += Projectile.velocity / 2;
                if (!Main.rand.NextBool(3))
                    d.noGravity = true;
                else d.scale *= 0.7f;
            }
        }
    }
}
