using Fargowiltas.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.Tiger
{
    public class DaiyouseiMinion : TouhouMinionBase
    {
        public override int frameCount => 4;
        public override int attackSpeed => 15;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.projFrames[Projectile.type] = 4;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 50;
            Projectile.height = 55;
        }

        public override void PostAI()
        {
            if (Main.rand.NextBool(10))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.JungleSpore, Alpha: 100, Scale: 0.7f);
                d.velocity *= 0.2f;
                d.noGravity = true;
                d.fadeIn = 1f;
            }
        }

        public override void MinionAttack(Vector2 target)
        {
            int leaf = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center,
                Projectile.SafeDirectionTo(target) * 12, ModContent.ProjectileType<DaiyoLeaf>(),
                (int)(Projectile.damage * 0.3f), Projectile.knockBack, Projectile.owner);

            if (leaf > 0)
            {
                Projectile leafProj = Main.projectile[leaf];
                FargoGlobalProjectile.SplitProj(leafProj, 3);
            }
        }
    }
}
