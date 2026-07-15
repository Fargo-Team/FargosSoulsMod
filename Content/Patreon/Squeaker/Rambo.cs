using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.Squeaker
{
    public class Rambo : ModProjectile
    {
        int column = 0;
        int row = 0;
        int frameDelay = 0;
        int blinkTimer = 0;
        int sitTimer = 0;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 7;
            Main.projPet[Type] = true;
            //crying bc character preview physically cannot process the idea of custom drawing or sheet 
            ProjectileID.Sets.CharacterPreviewAnimations[Type] = ProjectileID.Sets.SimpleLoop(0, 1).WithOffset(new(-18, 0)).WithSpriteDirection(-1);
        }

        public override void SetDefaults()
        {
            Projectile.netImportant = true;
            Projectile.width = 50;
            Projectile.height = 40;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft *= 5;
            Projectile.aiStyle = ProjAIStyleID.Pet;
            AIType = ProjectileID.Puppy;
        }

        public override bool PreAI()
        {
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
                    }
                    break;
                default: //not flying to player
                    {
                        Projectile.ai[2] = 0;

                        foreach (Projectile p in Main.projectile.Where(p => p.active && p.aiStyle == Projectile.aiStyle && p.whoAmI != Projectile.whoAmI))
                        {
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
                                if (sitTimer >= 720)
                                {
                                    sitTimer = 720;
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
                            }
                            //if not moving, frame is 0 as default
                        }
                    }
                    break;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D dog = TextureAssets.Projectile[Type].Value;
            int num156 = dog.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
            int xpos = dog.Width / 7;
            int y3 = num156 * row; //ypos of upper left corner of sprite to draw
            int x3 = xpos * column;
            Rectangle rectangle = new(x3, y3, xpos, num156);
            Vector2 origin2 = rectangle.Size() / 2f;
            Vector2 drawOffset = Vector2.UnitY * -8 * Projectile.scale;

            SpriteEffects effects = Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            Main.EntitySpriteDraw(dog, Projectile.Center + drawOffset - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), rectangle, Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, effects, 0);

            if (Projectile.ai[2] == 1)
            {
                dog = TextureAssets.Projectile[ModContent.ProjectileType<Dingo>()].Value;
                num156 = dog.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
                xpos = dog.Width / 7;
                y3 = num156 * row; //ypos of upper left corner of sprite to draw
                x3 = xpos * column;
                rectangle = new(x3, y3, xpos, num156);
                origin2 = rectangle.Size() / 2f;

                drawOffset = new Vector2(-6 * Projectile.spriteDirection, 36).RotatedBy(Projectile.rotation);

                Main.EntitySpriteDraw(dog, Projectile.Center + drawOffset - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), rectangle, Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, effects, 0);
            }

            return false;
        }
    }
}