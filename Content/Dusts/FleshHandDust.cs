using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Dusts
{
    internal class FleshHandDust : ModDust
    {
        //this is literally just normal red torch dust but with customdata yeahhhhhhhh
        public override string Texture => null;
        public override void OnSpawn(Dust dust)
        {
            dust.noGravity = true;
            int desiredVanillaDustTexture = DustID.CrimsonTorch;
            int frameX = desiredVanillaDustTexture * 10 % 1000;
            int frameY = desiredVanillaDustTexture * 10 / 1000 * 30 + Main.rand.Next(3) * 10;
            dust.frame = new Rectangle(frameX, frameY, 8, 8);
        }
        public override bool Update(Dust dust)
        {
            dust.scale -= 0.04f;
            if (dust.customData is Player p)
            {
                dust.position += p.position - p.oldPosition;
            }
            return true;
        }
        public override Color? GetAlpha(Dust dust, Color lightColor) => new Color(255, 200, 200, 0) * ((255f - dust.alpha) / 255f);
    }
}
