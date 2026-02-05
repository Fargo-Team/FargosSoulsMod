using System;
using System.Collections.Generic;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Dusts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class FleshHandHeld : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/BossWeapons", Name);
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 2;
        }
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
            if (!player.Alive())
                Projectile.Kill();
            Vector2 pcenter = player.RotatedRelativePoint(player.MountedCenter);

            Timer += 1; //TODO: refactor timer and shoot conditionals so that this can work with attack speed

            //weird vanilla thing used by cbc which allows it to turn in place
            Vector2 directionToMouse = Main.screenPosition + new Vector2(Main.mouseX, Main.mouseY) - pcenter;
            if (player.gravDir == -1f)
                directionToMouse.Y = Main.screenHeight - Main.mouseY + Main.screenPosition.Y - pcenter.Y;
            directionToMouse.Normalize();
            if (float.IsNaN(directionToMouse.X) || float.IsNaN(directionToMouse.Y))
                directionToMouse = -Vector2.UnitY;
            directionToMouse *= player.HeldItem.shootSpeed * Projectile.scale;
            if (directionToMouse.X != Projectile.velocity.X || directionToMouse.Y != Projectile.velocity.Y)
                Projectile.netUpdate = true;
            Projectile.velocity = directionToMouse;

            //other weird vanilla thing to center it on the hand
            Vector2 handOffset = Main.OffsetsPlayerOnhand[player.bodyFrame.Y / 56] * 2f;
            if (player.direction != 1)
                handOffset.X = player.bodyFrame.Width - handOffset.X;
            if (player.gravDir != 1f)
                handOffset.Y = player.bodyFrame.Height - handOffset.Y;

            handOffset -= new Vector2(player.bodyFrame.Width - player.width, player.bodyFrame.Height - 42) / 2f;
            Projectile.Center = player.RotatedRelativePoint(player.MountedCenter - new Vector2(20f, 42f) / 2f + handOffset, reverseRotation: false, addGfxOffY: false) - Projectile.velocity;

            //dust
            if (player.HandPosition != null)
            {
                Dust e = Dust.NewDustPerfect(player.HandPosition.Value - player.velocity, DustID.Blood, Alpha: 100);
                if (!Main.rand.NextBool(3))
                    e.noGravity = true;
                e.velocity += 3 * (Projectile.rotation + MathHelper.PiOver2).ToRotationVector2();
                e.velocity += player.velocity;

                if (Timer >= 65 && Timer < 88)
                {
                    float randRot = Main.rand.NextFloat(0, MathHelper.TwoPi);
                    float mult = Main.rand.NextFloat(0.75f, 1.5f);
                    Vector2 pos = Projectile.Center + Vector2.Normalize(Projectile.velocity) * 24 + new Vector2(0, -5 * mult);
                    for (int k = 0; k < 3; k++)
                    {
                        Dust b = Dust.NewDustPerfect(pos + 50 * mult * Vector2.UnitX.RotatedBy(randRot), ModContent.DustType<FleshHandDust>(), -5 * mult * Vector2.UnitX.RotatedBy(randRot), Alpha: 100, Scale: 1.5f);
                        b.customData = player;
                    }
                }
            }

            //frame
            if (Timer >= 65 && Timer < 130)
                Projectile.frame = 1;
            else Projectile.frame = 0;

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
                        //dont consume mana on first shot since holdout spawn does that
                        bool mana = Timer == 1 || player.CheckMana(player.HeldItem, pay: true);
                        if (mana)
                        {
                            Vector2 vel = Vector2.Normalize(Projectile.velocity) * 10;
                            if (float.IsNaN(vel.X) || float.IsNaN(vel.Y))
                                vel = -Vector2.UnitY;
                            if (!hungry) vel = vel.RotatedByRandom(MathHelper.Pi / 20);
                            else vel *= 2;
                            int dmg = (int)(Projectile.damage * (hungry ? 0.5f : 1));
                            int type = hungry ? ModContent.ProjectileType<FleshHandHungry>() : ModContent.ProjectileType<FleshHandLaser>();
                            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center + vel, vel, type, dmg, Projectile.knockBack, Projectile.owner, 0f);

                            //dust
                            if (!hungry)
                            {
                                for (int i = 0; i < 10; i++)
                                {
                                    Vector2 dvel = vel.RotatedByRandom(MathHelper.Pi / 20) * Main.rand.NextFloat(0.4f, 0.6f);
                                    Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(5, 5) + (dvel * 5), DustID.PurpleTorch, Alpha: 100, Scale: 2);
                                    d.noGravity = true;
                                    d.velocity = dvel + player.velocity;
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
                        else Projectile.Kill();
                    }
                }
                else Projectile.Kill();
            }
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = TextureAssets.Projectile[Type].Value;
            int sizeY = TextureAssets.Projectile[Type].Height() / Main.projFrames[Type];
            int frameY = sizeY * Projectile.frame;
            Vector2 drawPos = (Projectile.position + new Vector2(Projectile.width, Projectile.height) / 2f + Vector2.UnitY * Projectile.gfxOffY - Main.screenPosition).Floor();
            SpriteEffects dir = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            if (Projectile.frame == 1 && Projectile.ai[0] < 100)
                drawPos += Main.rand.NextVector2CircularEdge(1, 1); //shaking effect

            Main.EntitySpriteDraw(t, drawPos, new Rectangle(0, frameY, t.Width, sizeY), Projectile.GetAlpha(lightColor), Projectile.rotation, new Vector2(t.Width / 2f, sizeY / 2f), Projectile.scale, dir);

            return false;
        }

        public override void OnKill(int timeLeft)
        {
            //save the cooldown from a hungry being made, dont want to be able to ignore it by releasing click
            if (Timer >= 100 && Timer < 150)
                Main.player[Projectile.owner].SetDummyItemTime((int)Math.Abs(Timer - 150));

            //also prevent spam clicking with the first laser
            else if (Timer < 10)
                Main.player[Projectile.owner].SetDummyItemTime((int)Math.Abs(Timer - 10));
        }
    }
}