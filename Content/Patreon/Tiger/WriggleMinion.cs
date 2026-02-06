using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using Microsoft.Xna.Framework;


namespace FargowiltasSouls.Content.Patreon.Tiger
{
    
    public class WriggleMinion : TouhouMinionBase
    {
        public override int frameCount => 3;
        public override int attackSpeed => 60;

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
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Firefly, Alpha: 100, Scale: 1.4f);
                d.velocity *= 0f;
            }
        }

        //-wriggle shoots a swarm of bugs that do the bee projectile behavior 
        public override void MinionAttack(Vector2 target)
        {
            //spawn a ring of bugs
            FargoSoulsUtil.XWay(4, Projectile.GetSource_FromThis(), Projectile.Center, ModContent.ProjectileType<WriggleFly>(), 3, Projectile.damage / 3, 0);
        }
    }
}
