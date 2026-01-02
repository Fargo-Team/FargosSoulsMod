using System;
using FargowiltasSouls.Content.Dusts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class FleshHandHeld : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;
        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.hide = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.FargoSouls().DeletionImmuneRank = 1;
        }

        ref float Timer => ref Projectile.ai[0];
        public override bool? CanDamage() => false;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            Vector2 pcenter = player.RotatedRelativePoint(player.MountedCenter);

            Timer += 1; //TODO: refactor shoot conditionals so that this can work with attack speed

            //weird vanilla thing used by cbc which allows it to turn in place
            Vector2 value5 = Main.screenPosition + new Vector2(Main.mouseX, Main.mouseY) - pcenter;
            if (player.gravDir == -1f)
                value5.Y = Main.screenHeight - Main.mouseY + Main.screenPosition.Y - pcenter.Y;
            Vector2 vector10 = Vector2.Normalize(value5);
            if (float.IsNaN(vector10.X) || float.IsNaN(vector10.Y))
                vector10 = -Vector2.UnitY;
            vector10 *= player.HeldItem.shootSpeed * Projectile.scale;
            if (vector10.X != Projectile.velocity.X || vector10.Y != Projectile.velocity.Y)
                Projectile.netUpdate = true;
            Projectile.velocity = vector10;

            //dust on hand
            if (Timer >= 65 && Timer < 88 && player.HandPosition != null)
            {
                float randRot = Main.rand.NextFloat(0, MathHelper.TwoPi);
                float mult = Main.rand.NextFloat(0.75f, 1.5f);
                Vector2 pos = player.HandPosition.Value + new Vector2(0, -5 * mult);
                for (int k = 0; k < 3; k++)
                {
                    Dust d = Dust.NewDustPerfect(pos + 50 * mult * Vector2.UnitX.RotatedBy(randRot), ModContent.DustType<FleshHandDust>(), -5 * mult * Vector2.UnitX.RotatedBy(randRot), Alpha: 100, Scale: 1.5f);
                    d.customData = player;
                }
            }

            if (Main.myPlayer == Projectile.owner)
            {
                bool canShoot = Timer == 1f || (Timer < 60 && Timer % 10f == 0f) || Timer == 100;

                if (player.channel && !player.noItems && !player.CCed)
                {
                    if (Timer == 150f)
                        Projectile.Kill();
                    else if (canShoot)
                    {
                        bool hungry = Timer == 100;
                        bool mana = player.CheckMana(player.HeldItem, pay: true);
                        if (mana)
                        {
                            Vector2 vel = Vector2.Normalize(Projectile.velocity) * 10;
                            if (float.IsNaN(vel.X) || float.IsNaN(vel.Y))
                                vel = -Vector2.UnitY;
                            if (!hungry) vel = vel.RotatedByRandom(MathHelper.Pi / 20);
                            else vel *= 2;
                            int dmg = (int)(Projectile.damage * (hungry ? 0.75f : 1));
                            int type = hungry ? ModContent.ProjectileType<Hungry>() : ModContent.ProjectileType<FleshHandLaser>();
                            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vel, type, dmg, Projectile.knockBack, Projectile.owner, 0f);

                            //dust
                            if (!hungry)
                            {
                                for (int i = 0; i < 10; i++)
                                {
                                    Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(5, 5), DustID.PurpleTorch, Alpha: 100, Scale: 2);
                                    d.noGravity = true;
                                    d.velocity *= 0;
                                    d.velocity = vel.RotatedByRandom(MathHelper.Pi / 20) * Main.rand.NextFloat(0.4f, 0.6f);
                                    d.velocity += player.velocity;
                                }
                            }
                            else
                            {
                                for (int i = 0; i < 25; i++)
                                {
                                    Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(5, 5), DustID.Blood, Scale: 2);
                                    d.velocity *= 0;
                                    d.velocity = vel.RotatedByRandom(MathHelper.Pi / 8) * Main.rand.NextFloat(0.2f, 0.8f);
                                    d.velocity += player.velocity;
                                    if (!Main.rand.NextBool(3))
                                    {
                                        d.noGravity = true;
                                        d.velocity *= 2f;
                                    }
                                    else
                                    {
                                        d.fadeIn = 2;
                                        d.velocity /= 2;
                                    }
                                }
                            }
                        }
                    }
                }
                else Projectile.Kill();
            }
        }

        public override void OnKill(int timeLeft)
        {
            //save the cooldown from a hungry being made, dont want to be able to ignore it by releasing click
            if (Timer >= 100 && Timer < 150)
                Main.player[Projectile.owner].SetDummyItemTime((int)Math.Abs(Timer - 150));
        }
    }
}