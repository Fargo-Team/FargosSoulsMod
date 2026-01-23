using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.Gittle
{
    public class RoombaPetProj : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 16;
            Main.projPet[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.Turtle);
            AIType = ProjectileID.Turtle;
        }

        public override bool PreAI()
        {
            Player player = Main.player[Projectile.owner];
            player.turtle = false; // Relic from AIType
            return true;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            PatreonPlayer modPlayer = player.GetModPlayer<PatreonPlayer>();
            if (player.dead)
            {
                modPlayer.RoombaPet = false;
            }
            if (modPlayer.RoombaPet)
            {
                Projectile.timeLeft = 2;
            }

            if (Math.Abs(Projectile.velocity.X) > 0.5f || Projectile.ai[0] == 1)
            {
                Vector2 pos = Projectile.Bottom + Vector2.UnitX * 16 * Projectile.direction + Main.rand.NextVector2Square(-6, 0);
                if (Projectile.ai[0] == 1)
                    pos = Projectile.Bottom;
                Dust d = Dust.NewDustPerfect(pos, DustID.Snow);
                d.noGravity = true;
                d.velocity *= 0.3f;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}