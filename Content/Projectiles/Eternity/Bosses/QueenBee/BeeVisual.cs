using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.QueenBee
{
    public class BeeVisual : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_181";

        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Bee");
            Main.projFrames[Projectile.type] = 4;
        }

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 600;
            Projectile.aiStyle = -1;

            Projectile.hide = true;
        }
        public override bool? CanDamage() => false;
        public ref float Duration => ref Projectile.ai[0];
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (Projectile.hide)
                overPlayers.Add(index);
        }
        public override void AI()
        {
            Projectile.spriteDirection = Math.Sign(Projectile.velocity.X);
            Projectile.rotation = Projectile.velocity.X * .1f;

            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 3)
                    Projectile.frame = 0;
            }

            if ((Projectile.wet || Projectile.lavaWet) && !Projectile.honeyWet) //die in liquids
            {
                Projectile.Kill();
            }

            if (++Projectile.ai[2] > Duration)
            {
                Projectile.Opacity -= 0.05f;
                Projectile.position = Projectile.Center;
                Projectile.scale -= 0.05f;
                Projectile.width = Projectile.height = (int)(Projectile.scale * 16);
                Projectile.Center = Projectile.position;

                if (Projectile.Opacity < 0.2f)
                    Projectile.Kill();
            }

            Projectile.tileCollide = false;
        }

    }
}