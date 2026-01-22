using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.Tiger
{
    public class RumiaMinion : TouhouMinionBase
    {
        public override int frameCount => 3;
        public override int attackSpeed => 300;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.projFrames[Projectile.type] = 3;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 40;
            Projectile.height = 40;
        }

        public override void PostAI()
        {
            if (Main.rand.NextBool(6))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Water_Hallowed, Alpha: 100);
                d.velocity *= 0.7f;
                d.velocity.Y -= 2;
                d.noGravity = true;
            }
        }

        //-rumia tosses orb that moves and grows in size doing damage to anything in it before going away.
        public override void MinionAttack(Vector2 target)
        {
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center,
                Projectile.SafeDirectionTo(target) * 2, ModContent.ProjectileType<RumiaOrb>(),
                Projectile.damage, Projectile.knockBack, Projectile.owner);
        }
    }
}
