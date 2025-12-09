using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.Sasha
{
    public class Bubble : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.Bubble);
            AIType = ProjectileID.Bubble;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 1;

            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 7;
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer)
            {
                Vector2 speed = 5f * Vector2.UnitX.RotatedByRandom(2 * Math.PI);
                for (int i = 0; i < 4; i++)
                {
                    int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, speed.RotatedBy(2 * Math.PI / 4 * i), ModContent.ProjectileType<WaterStream>(), Projectile.damage, Projectile.knockBack, Projectile.owner, ai2: 1);
                    if (p != Main.maxProjectiles)
                    {
                        Main.projectile[p].DamageType = DamageClass.Magic;
                        Main.projectile[p].usesLocalNPCImmunity = false;
                        Main.projectile[p].usesIDStaticNPCImmunity = true;
                        Main.projectile[p].idStaticNPCHitCooldown = 10;
                        Main.projectile[p].penetrate = 5;
                    }
                }
            }
        }
    }
}
