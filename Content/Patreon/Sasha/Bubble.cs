using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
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
            Projectile.width = Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.aiStyle = ProjAIStyleID.Bubble;
            AIType = ProjectileID.Bubble;
            Projectile.timeLeft = 100;
            Projectile.ignoreWater = true;

            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 1;
            Projectile.alpha = 100;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 7;
        }

        public override Color? GetAlpha(Color lightColor) => base.GetAlpha(lightColor);

        public override void OnSpawn(IEntitySource source)
        {
            if (source is EntitySource_ItemUse_WithAmmo e && e.Item is Item i && i.ModItem is MissDrakovisFishingPole MDFP && MDFP.ItemMode == 1)
            {
                Ranged = true;
                ShootSpeed = i.shootSpeed;
                Projectile.DamageType = DamageClass.Ranged;
                Projectile.usesIDStaticNPCImmunity = false;
                Projectile.idStaticNPCHitCooldown = -1;
                Projectile.timeLeft = Main.rand.Next(45, 56);
            }
        }

        public override void AI()
        {
            if (!Main.dedServ)
                Lighting.AddLight(Projectile.Center, TorchID.Pink);

            Projectile.alpha = 100;
            Projectile.scale = 1;
        }

        public override bool? CanDamage() => Ranged ? false : base.CanDamage();

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
                Projectile.velocity.X = -oldVelocity.X;
            if (Projectile.velocity.Y != oldVelocity.Y)
                Projectile.velocity.Y = -oldVelocity.Y;
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer)
            {
                int Type = (int)Projectile.ai[2];
                if (!Ranged)
                {
                    SoundEngine.PlaySound(SoundID.Item85, Projectile.Center);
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
                    SoundEngine.PlaySound(SoundID.Item96, Projectile.Center);
                    int num347 = Main.rand.Next(5, 9);
                    for (int num348 = 0; num348 < num347; num348++)
                    {
                        Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.BubbleBurst_Pink, Alpha: 100, Scale: 1.4f);
                        d.velocity *= 2f;
                        d.position = Vector2.Lerp(d.position, Projectile.Center, 0.5f);
                        d.noGravity = true;
                    }

                    Vector2 velocity = Vector2.Normalize(Main.MouseWorld - Projectile.Center);
                    velocity *= ShootSpeed;
                    int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity, Type, Projectile.damage, Projectile.knockBack);
                    if (p.IsWithinBounds(Main.maxProjectiles))
                    {
                        //fix incorrect rotation on first frame of spawn
                        Main.projectile[p].rotation = velocity.ToRotation() + MathHelper.PiOver2; 
                    }
                }
            }
        }
    }
}
