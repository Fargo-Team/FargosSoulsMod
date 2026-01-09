using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Dusts
{
    internal class RockslideDust : ModDust
    {
        public override string Texture => null;
        public override void OnSpawn(Dust dust)
        {
            dust.noGravity = true;
            dust.alpha = 255;
            int desiredVanillaDustTexture = DustID.Lihzahrd;
            int frameX = desiredVanillaDustTexture * 10 % 1000;
            int frameY = desiredVanillaDustTexture * 10 / 1000 * 30 + Main.rand.Next(3) * 10;
            dust.frame = new Rectangle(frameX, frameY, 8, 8);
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
