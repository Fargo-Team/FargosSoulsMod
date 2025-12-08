using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.Sasha
{
    public class WaterStream : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.WaterStream);
            AIType = ProjectileID.WaterStream;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 60;
        }

        public override bool PreAI()
        {
            bool mage = Projectile.ai[2] == 1;
            Projectile.ai[0] = 0; //no vanilla dust or gravity

            int type = mage ? DustID.BubbleBurst_Pink : DustID.BubbleBurst_Green;
            if (mage)
            {
                DelegateMethods.v3_1 = new Vector3(0.5f, 0.205f, 0.35f); //(R: 255, G: 105, B: 180, A: 255)
                Utils.PlotTileLine(Projectile.Center, Projectile.Center + Projectile.velocity, 10, DelegateMethods.CastLightOpen);
            }

            Projectile.velocity.Y += 0.15f;
            int offset = 6;
            Vector2 offsetpos = new(Projectile.position.X + offset, Projectile.position.Y + offset);
            if (Projectile.timeLeft % 3 == 0 || !mage)
            {
                for (int i = 0; i < 3; i++)
                {
                    Dust d = Dust.NewDustDirect(offsetpos, Projectile.width - offset * 2, Projectile.height - offset * 2, type, Alpha: 100, Scale: 1.6f);
                    d.velocity *= 0.3f;
                    d.velocity += Projectile.velocity / 2;
                    d.position -= Projectile.velocity / 3f * i;
                    d.noGravity = true;
                }
                if (Main.rand.NextBool(8))
                {
                    Dust r = Dust.NewDustDirect(offsetpos, Projectile.width - offset * 2, Projectile.height - offset * 2, type, Alpha: 100, Scale: 1.2f);
                    r.velocity *= 0.5f;
                    r.velocity += Projectile.velocity / 4;
                }
            }
            return base.PreAI();
        }
    }
}