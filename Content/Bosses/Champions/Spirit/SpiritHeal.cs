using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Spirit
{
    public class SpiritHeal : SpiritSpirit
    {
        public override bool? CanDamage()
        {
            return false;
        }

        public override void AI()
        {
            if (--Projectile.ai[1] < 0 && Projectile.ai[1] > -300)
            {
                NPC n = FargoSoulsUtil.NPCExists(Projectile.ai[0], ModContent.NPCType<SpiritChampion>());
                if (n.TypeAlive<SpiritChampion>())
                {
                    if (Projectile.Distance(n.Center) > 50) //stop homing when in certain range
                    {
                        for (int i = 0; i < 3; i++) //make up for real spectre bolt having 3 extraUpdates
                        {
                            Vector2 change = Projectile.SafeDirectionTo(n.Center) * 3f;
                            Projectile.velocity = (Projectile.velocity * 29f + change) / 30f;
                        }
                    }
                    else //die and feed it
                    {
                        if (FargoSoulsUtil.HostCheck)
                        {
                            n.life += Projectile.damage;
                            n.HealEffect(Projectile.damage);
                            if (n.life > n.lifeMax)
                                n.life = n.lifeMax;
                            Projectile.Kill();
                        }
                    }
                }
                else
                {
                    Projectile.Kill();
                }
            }

            for (int i = 0; i < 3; i++) //make up for real spectre bolt having 3 extraUpdates
            {
                Projectile.position += Projectile.velocity;
            }
        }
    }
}