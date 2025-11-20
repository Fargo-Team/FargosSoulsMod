using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Dusts
{
    internal class RitualDust : ModDust
    {
        public override void OnSpawn(Dust dust)
        {
            dust.noGravity = true;
            dust.noLight = true;
            dust.noLightEmittence = true;
        }

        public override bool Update(Dust dust)
        {
            if (dust.customData is Player player)
            {
                if (player.Hitbox.Contains(dust.position.ToPoint()))
                {
                    dust.active = false;
                }
                float distX() => player.Center.X - dust.position.X;
                float distY() => player.Center.Y - dust.position.Y;
                dust.velocity.X = distX() / 8f;
                dust.velocity.Y = distY() / 8f;
                dust.velocity *= 1.25f;
                dust.rotation = (float)Math.Atan2(distY(), distX()) + 1.57f;
            }
            else dust.active = false;

            return true;
        }
    }
}
