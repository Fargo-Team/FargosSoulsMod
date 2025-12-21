using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Dusts
{
    internal class RitualDust : ModDust
    {
        public override string Texture => null;
        public override void OnSpawn(Dust dust)
        {
            dust.noGravity = true;

            int desiredVanillaDustTexture = DustID.RuneWizard;
            int frameX = desiredVanillaDustTexture * 10 % 1000;
            int frameY = desiredVanillaDustTexture * 10 / 1000 * 30 + Main.rand.Next(3) * 10;
            dust.frame = new Rectangle(frameX, frameY, 8, 8);
        }

        public override bool Update(Dust dust)
        {
            if (dust.customData is Player player)
            {
                dust.scale += 0.03f;
                Vector2 dist = dust.position - player.Center;
                float length = dist.Length();
                length = 100f - length;
                if (length > 0f)
                    dust.scale -= length * 0.0015f;

                dist.Normalize();
                float speed = (2f - dust.scale) * 10f;
                dist *= 0f - speed;
                dust.velocity = (dust.velocity * 4f + dist) / 5f;
            }
            else dust.active = false;

            return true;
        }
        public override Color? GetAlpha(Dust dust, Color lightColor) => new Color(255, 255, 255, 0);
    }
}
