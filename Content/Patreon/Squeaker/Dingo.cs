using System;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.Squeaker
{
    public class Dingo : ModProjectile
    {
        int column = 0;
        int row = 0;
        int frameDelay = 0;
        int blinkTimer = 0;
        int sitTimer = 0;
        bool restingEars = false;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 7;
            Main.projPet[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            AIType = ProjectileID.Puppy;
            Projectile.netImportant = true;
            Projectile.width = 38;
            Projectile.height = 38;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft *= 5;
            Projectile.aiStyle = ProjAIStyleID.Pet;
        }
        public override bool PreAI()
        {
            //Projectile rambo = Main.projectile[Projectile.Rambo];
            Player player = Main.player[Projectile.owner];
            PatreonPlayer modPlayer = player.GetModPlayer<PatreonPlayer>();

            if (!player.active || player.dead || player.ghost)
            {
                modPlayer.TigerFood = false;
            }

            if (modPlayer.TigerFood)
            {
                Projectile.timeLeft = 2;
            }
            HandleAnimation();

            player.puppy = false;
            return base.PreAI();
        }
        private void HandleAnimation()
        {
            switch (Projectile.ai[0])
            {
                case 1: //flying to player
                    {
                        column = 6;
                        blinkTimer = 0;
                        sitTimer = 0;
                        if (++frameDelay % 6 == 0)
                        {
                            row++;
                            if (row > 3)
                            {
                                row = 0;
                                frameDelay = 0;
                            }
                        }

                        Projectile? ramb = Main.projectile.FirstOrDefault(p => p.active && p.type == ModContent.ProjectileType<Rambo>() && p.owner == Projectile.owner, null);
                        if (ramb != null && Projectile.velocity.Y != 0)
                        {
                            Projectile.hide = true;
                            ramb.ai[2] = 1;
                        }
                    }
                    break;
                default: //not flying to player
                    {
                        Projectile.hide = false;

                        foreach (Projectile p in Main.projectile.Where(p => p.active && p.aiStyle == Projectile.aiStyle && p.whoAmI != Projectile.whoAmI))
                        {
                            Main.NewText(p.Center.Distance(Main.player[Projectile.owner].Center));

                            if (p.Center.Distance(Projectile.Center) < 20 && Math.Abs(p.Center.X - Main.player[Projectile.owner].Center.X) <= 75)
                            {
                                if (Projectile.position.X < p.position.X)
                                    Projectile.position.X -= 1f;
                                else Projectile.position.X += 1f;
                            }
                        }

                        if (Projectile.velocity.Y != 0 && column == 6) //falling
                        {
                            goto case 1;
                        }
                        else if (Math.Abs(Projectile.velocity.Y) > 0 && column != 6)
                        {
                            column = 5;
                            row = 0;
                            frameDelay = 0;
                        }
                        else //not in air
                        {
                            if (Math.Abs(Projectile.velocity.X) > 0 && Math.Abs(Projectile.velocity.X) < 3) //walking
                            {
                                blinkTimer = 0;
                                sitTimer = 0;
                                column = 3;
                                if (++frameDelay % 6 == 0)
                                {
                                    row++;
                                    if (row > 6)
                                    {
                                        row = 0;
                                        frameDelay = 0;
                                    }
                                }
                            }
                            else if (Math.Abs(Projectile.velocity.X) >= 3)
                            {
                                if (row > 5)
                                    row = 0;
                                column = 4;
                                sitTimer = 0;
                                blinkTimer = 0;
                                if (++frameDelay % 3 == 0)
                                {
                                    row++;
                                    if (row > 5)
                                    {
                                        row = 0;
                                        frameDelay = 0;
                                    }
                                }
                            }
                            else
                            {
                                if (++sitTimer < 720)
                                {
                                    column = 0;
                                    if (row > 0 && blinkTimer < 170)
                                        row = 0;
                                    if (++blinkTimer % 180 == 0)
                                    {
                                        row++;
                                        blinkTimer = 170;
                                        if (row > 1)
                                        {
                                            blinkTimer = 0;
                                            row = 0;
                                        }
                                    }
                                }
                                if (sitTimer >= 720 && sitTimer < 1440)
                                {
                                    if (++frameDelay % 6 == 0 && column != 2)
                                    {
                                        column = 1;
                                        row++;
                                    }
                                    if (row == 3)
                                    {
                                        column = 2;
                                        row = 0;
                                    }
                                    if (++blinkTimer % 180 == 0 && column == 2)
                                    {
                                        row++;
                                        blinkTimer = 170;
                                        if (row > 1)
                                        {
                                            blinkTimer = 0;
                                            row = 0;
                                            frameDelay = 0;
                                        }
                                    }
                                }
                                if (sitTimer >= 1440)
                                {
                                    sitTimer = 1440;
                                    if (++frameDelay % 6 == 0)
                                    {
                                        if (!restingEars)
                                        {
                                            row = 3;
                                            restingEars = true;
                                        }
                                    }
                                    if (++blinkTimer % 180 == 0)
                                    {
                                        row++;
                                        blinkTimer = 170;
                                        if (row > 4)
                                        {
                                            blinkTimer = 0;
                                            row = 3;
                                            frameDelay = 0;
                                        }
                                    }
                                }
                            }
                            //if not moving, frame is 0 as default
                        }
                    }
                    break;
            }
            /*if (++Projectile.frameCounter >= 10)
            {
                Projectile.frameCounter = 0;
                // Or more compactly Projectile.frame = ++Projectile.frame % Main.projFrames[Type];
                if (++Projectile.frame >= Main.projFrames[Type])
                    Projectile.frame = 0;
            }*/
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;

            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / (7); //ypos of lower right corner of sprite to draw
            int xpos = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Width / (7);
            int y3 = num156 * (row); //ypos of upper left corner of sprite to draw
            int x3 = xpos * column;
            Rectangle rectangle = new(x3, y3, xpos, num156);
            Vector2 origin2 = rectangle.Size() / 2f;
            Vector2 drawOffset = Vector2.UnitY * 2 * Projectile.scale;

            SpriteEffects effects = Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            Main.EntitySpriteDraw(texture2D13, Projectile.Center + drawOffset - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, effects, 0);
            return false;
        }
    }
}