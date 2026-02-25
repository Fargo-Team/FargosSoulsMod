using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.Sasha
{
    public class Bubble : ModProjectile
    {
        private bool Ranged;
        private float ShootSpeed;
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

        public override void OnSpawn(IEntitySource source)
        {
            if (source is EntitySource_ItemUse_WithAmmo e && e.Item is Item i && i.ModItem is MissDrakovisFishingPole MDFP && MDFP.ItemMode == 1)
            {
                Ranged = true;
                ShootSpeed = i.shootSpeed;
                Projectile.DamageType = DamageClass.Ranged;
                Projectile.usesIDStaticNPCImmunity = false;
                Projectile.idStaticNPCHitCooldown = -1;
                Projectile.timeLeft /= 2;
            }
        }

        public override bool? CanDamage()
        {
            if (Ranged)
                return false;
            return base.CanDamage();
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer)
            {
                int Type = (int)Projectile.ai[2];
                if (!Ranged)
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
                else if (Type > 0 && Type <= ProjectileLoader.ProjectileCount)
                {
                    Vector2 velocity = Vector2.Normalize(Main.MouseWorld - Projectile.Center);
                    velocity *= ShootSpeed;
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity, Type, Projectile.damage, Projectile.knockBack);
                }
            }
        }
    }
}
