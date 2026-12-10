using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.AbomBoss
{
    public class AbomRocket : ModProjectile
    {
        public override string Texture => base.Texture + "Big";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.alpha = 0;
            Projectile.timeLeft = 600;
            Projectile.tileCollide = false;
            CooldownSlot = ImmunityCooldownID.Bosses;
        }

        public override void AI()
        {
            if (Projectile.ai[1] > 0) //when first spawned just move straight
            {
                Projectile.timeLeft++; //don't expire while counting down

                if (--Projectile.ai[1] == 0) //do for one tick right before homing
                {
                    Projectile.velocity = Vector2.Normalize(Projectile.velocity) * (Projectile.velocity.Length() + 6f);
                    Projectile.netUpdate = true;
                    for (int index1 = 0; index1 < 36; ++index1)
                    {
                        Vector2 vector2 = (Vector2.UnitX * -8f + -Vector2.UnitY.RotatedBy(index1 * 3.14159274101257 / 36 * 2, new Vector2()) * new Vector2(2f, 8f)).RotatedBy(Projectile.rotation - (float)Math.PI / 2, new Vector2());
                        int index2 = Dust.NewDust(Projectile.Center, 0, 0, DustID.OrangeTorch, 0.0f, 0.0f, 0, new Color(), 1f);
                        Main.dust[index2].scale = 1f;
                        Main.dust[index2].noGravity = true;
                        Main.dust[index2].position = Projectile.Center + vector2 * 6f;
                        Main.dust[index2].velocity = Projectile.velocity * 0.0f;
                    }
                }
            }
            else //start homing
            {
                if (Projectile.ai[0] >= 0 && Projectile.ai[0] < Main.maxPlayers) //have target
                {
                    float whenToStop = Projectile.ai[2] == 0 ? 45 : 20;
                    if (--Projectile.ai[1] > -whenToStop) //only home for a bit
                    {
                        double num4 = (Main.player[(int)Projectile.ai[0]].Center - Projectile.Center).ToRotation() - (double)Projectile.velocity.ToRotation();
                        if (num4 > Math.PI)
                            num4 -= 2.0 * Math.PI;
                        if (num4 < -1.0 * Math.PI)
                            num4 += 2.0 * Math.PI;
                        Projectile.velocity = Projectile.velocity.RotatedBy(num4 * 0.05f, new Vector2());
                    }
                }
                else //retarget
                {
                    Projectile.ai[0] = Player.FindClosest(Projectile.Center, 0, 0);
                }

                Projectile.tileCollide = true;
                if (++Projectile.localAI[0] > 20)
                {
                    Projectile.localAI[0] = 0f;
                    int max = 12;
                    for (int index1 = 0; index1 < max; ++index1)
                    {
                        Vector2 vector2 = (Vector2.UnitX * -8f + -Vector2.UnitY.RotatedBy(index1 * 3.14159274101257 / max * 2, new Vector2()) * new Vector2(2f, 4f)).RotatedBy(Projectile.rotation - (float)Math.PI / 2, new Vector2());
                        int index2 = Dust.NewDust(Projectile.Center, 0, 0, DustID.OrangeTorch, 0.0f, 0.0f, 0, new Color(), 1f);
                        Main.dust[index2].scale = 1f;
                        Main.dust[index2].noGravity = true;
                        Main.dust[index2].position = Projectile.Center + vector2 * 2f;
                        Main.dust[index2].velocity = Projectile.velocity * 0.0f;
                    }
                }
            }

            Projectile.rotation = Projectile.velocity.ToRotation() + (float)Math.PI / 2;

            Vector2 vector21 = Vector2.UnitY.RotatedBy(Projectile.rotation) * 8f * 2;
            Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.OrangeTorch, Vector2.Zero);
            d.position = Projectile.Center + vector21;
            d.noGravity = true;

            if (++Projectile.frameCounter >= 3)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= Main.projFrames[Type])
                    Projectile.frame = 0;
            }

            AbomBoss.KillProjectileOutsideBorder(Projectile);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Bleeding, 240);
            if (ModeHandler.EternityMode)
                target.AddBuff(ModContent.BuffType<AbomFangBuff>(), 240);
            Projectile.timeLeft = 0;
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 8; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.InfernoFork);
                Main.dust[d].velocity *= 3;
                if (!Main.rand.NextBool(3))
                    Main.dust[d].noGravity = true;
                else Main.dust[d].velocity /= 2f;
            }

            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = 112;
            Projectile.position.X -= Projectile.width / 2;
            Projectile.position.Y -= Projectile.height / 2;
            for (int index = 0; index < 4; ++index)
                Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(Projectile.width / 2, Projectile.height / 2), DustID.Smoke);
            for (int index1 = 0; index1 < 20; ++index1)
            {
                Dust index2 = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(Projectile.width / 2, Projectile.height / 2), DustID.InfernoFork, Scale: 1.2f);
                index2.noGravity = true;
            }
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;
            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale * 0.7f, SpriteEffects.None, 0);
            return false;
        }
    }
}