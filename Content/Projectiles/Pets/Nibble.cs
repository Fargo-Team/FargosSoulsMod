using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Pets
{
    public class Nibble : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Pets", Name);
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 9;
            Main.projPet[Projectile.type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.CursedSapling);
            AIType = ProjectileID.CursedSapling;
            Projectile.width = 24;
            Projectile.height = 40;
            Projectile.scale = 0.8f;
        }

        public override bool PreAI()
        {
            Main.player[Projectile.owner].cSapling = false; // Relic from AIType
            return true;
        }

        private float realFrameCounter;
        private int realFrame;
        private bool shivering;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            if (!player.active || player.dead || player.ghost)
                modPlayer.Nibble = false;

            if (modPlayer.Nibble)
                Projectile.timeLeft = 2;

            shivering = player.ZoneSnow;

            const int firstFlyFrame = 6;

            Projectile.rotation = 0;

            if (Projectile.tileCollide) //walking
            {
                //wavedash away if too close
                if (player.velocity.X == 0 && Math.Abs(player.Bottom.Y - Projectile.Bottom.Y) < 16 * 2
                    && Math.Abs(player.Center.X - Projectile.Center.X) < 16 * (Projectile.velocity.X == 0 ? 1 : 3))
                {
                    Projectile.velocity.X += 0.115f * (Projectile.Center.X == player.Center.X ? -player.direction : Math.Sign(Projectile.Center.X - player.Center.X));
                }

                //faster
                if (!Collision.SolidCollision(Projectile.position + Projectile.velocity.X * Vector2.UnitX, Projectile.width, Projectile.height))
                    Projectile.position.X += Projectile.velocity.X;

                if (Math.Abs(Projectile.velocity.X) < 0.1f)
                {
                    realFrameCounter = 0;
                    realFrame = 0;

                    Projectile.spriteDirection = player.Center.X < Projectile.Center.X ? 1 : -1;
                }
                else
                {
                    realFrameCounter += Math.Abs(Projectile.velocity.X);

                    if (++realFrameCounter > 5)
                    {
                        realFrameCounter = 0;
                        if (++realFrame > firstFlyFrame - 1)
                            realFrame = 0;
                    }
                }

                Projectile.ai[2] = 0;
            }
            else //flying
            {
                if (Projectile.velocity != Vector2.Zero)
                {
                    const int rampupTime = 480;
                    float lerp = Math.Min(++Projectile.ai[2] / rampupTime, 1f);
                    float betterHoming = 0.03f * lerp;
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(player.Center) * Projectile.velocity.Length(), betterHoming);

                    Projectile.rotation = Projectile.velocity.ToRotation();
                    if (Projectile.spriteDirection > 0)
                        Projectile.rotation += MathHelper.Pi;
                }

                if (++realFrameCounter > 3)
                {
                    realFrameCounter = 0;
                    realFrame++;
                }

                if (realFrame < firstFlyFrame || realFrame >= Main.projFrames[Projectile.type])
                    realFrame = firstFlyFrame;
            }
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = Main.player[Projectile.owner].Center.Y > Projectile.Bottom.Y;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * realFrame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            SpriteEffects effects = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Vector2 drawoffset = 3.4f * Vector2.UnitY;
            if (shivering)
                drawoffset.X += Main.rand.NextFloat(-1f, 1f);

            Main.EntitySpriteDraw(texture2D13, Projectile.Center + drawoffset - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, effects, 0);
            return false;
        }
    }
}