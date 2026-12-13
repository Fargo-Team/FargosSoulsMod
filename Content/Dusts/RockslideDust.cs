using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Dusts
{
    public class RockslideDust : ModDust
    {
        public override string Texture => null;
        public override void OnSpawn(Dust dust)
        {
            dust.noGravity = true;
            dust.alpha = 255;
            dust.SetDustTexture(DustID.Lihzahrd);
        }

        public override bool Update(Dust dust)
        {
            if (dust.alpha > 100)
                dust.alpha -= 20;

            if (dust.customData != null && dust.customData is Projectile p)
            {
                if (dust.alpha <= 100)
                {
                    if (p.Hitbox.Distance(dust.position) > 1)
                    {
                        if (p.ai[2] == 0)
                        {
                            dust.velocity = FargoSoulsUtil.SmartAccel(dust.position, p.Center, dust.velocity, 2f, 2f);
                            dust.scale += 0.03f;
                        }
                        else dust.active = false;
                    }
                    else dust.active = false;
                }

                if (Main.player[p.owner] != null)
                    dust.position += Main.player[p.owner].position - Main.player[p.owner].oldPosition;
            }

            return true;
        }
    }
}
