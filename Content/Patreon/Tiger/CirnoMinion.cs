using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.Tiger
{
    //-and cirno tosses a ice cube that when it makes contact shatters into little ice shard projectiles that just kinds damage the general area where it landed. Also I would be willing to even forego the name easter egg thing I got if there's a small chance the ice cube has a frog in it and also spawns a frog when it makes contact.*/
    public class CirnoMinion : TouhouMinionBase
    {
        public override int frameCount => 3;
        public override int attackSpeed => 30;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.projFrames[Projectile.type] = 3;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 60;
            Projectile.height = 40;
        }

        public override void PostAI()
        {
            if (Main.rand.NextBool(6))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.IceTorch, Alpha: 100, Scale: 1.4f);
                d.velocity *= 0.7f;
                d.noGravity = true;
                d.noLight = true;
            }
        }

        public override void MinionAttack(Vector2 target)
        {
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center,
                Projectile.SafeDirectionTo(target) * 12, ModContent.ProjectileType<CirnoIceCube>(),
                Projectile.damage, Projectile.knockBack, Projectile.owner);
        }
    }
}
