using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.Sasha
{
    public class PufferRang : ModProjectile
    {
        public int timer;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.friendly = true;
            Projectile.width = 64;
            Projectile.height = 64;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 7;
        }

        public override void AI()
        {
            // here's my poor reimplementation of vanilla boomerang AI -Habble
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (Projectile.ai[0] == 0f)
            {
                Projectile.ai[1] += 1f;
                if (Projectile.ai[1] >= 30f)
                {
                    Projectile.ai[0] = 1f;
                    Projectile.ai[1] = 0f;
                    Projectile.netUpdate = true;
                }
            }
            else
            {
                Player owner = Main.player[Projectile.owner];
                float returningSpeed = 2f * 15f;
                float projAccel = 3f;
                ref Vector2 vel = ref Projectile.velocity;
                float xDistance = owner.Center.X - Projectile.Center.X;
                float yDistance = owner.Center.Y - Projectile.Center.Y;
                float distance = (float)Math.Sqrt((double)(xDistance * xDistance + yDistance * yDistance));
                if (distance > 3000f)
                {
                    Projectile.Kill();
                }
                distance = returningSpeed / distance;
                xDistance *= distance;
                yDistance *= distance;
                if (vel.X < xDistance)
                {
                    vel.X += projAccel;
                    if (vel.X < 0f && xDistance > 0f)
                        vel.X += projAccel;
                }
                else if (vel.X > xDistance)
                {
                    vel.X -= projAccel;
                    if (vel.X > 0f && xDistance < 0f)
                        vel.X -= projAccel;
                }
                if (vel.Y < yDistance)
                {
                    vel.Y += projAccel;
                    if (vel.Y < 0f && yDistance > 0f)
                        vel.Y += projAccel;
                }
                else if (vel.Y > yDistance)
                {
                    vel.Y -= projAccel;
                    if (vel.Y > 0f && yDistance < 0f)
                        vel.Y -= projAccel;
                }
                if (Projectile.owner == Main.myPlayer)
                    if (Projectile.Hitbox.Intersects(owner.Hitbox))
                        Projectile.Kill();
            }

            if (Projectile.timeLeft % 2 == 0)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.ShimmerTorch);
                d.noGravity = true;
                d.velocity *= 2;
            }

            Projectile.position += Projectile.velocity / 240f * timer++; //gradually speed up
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.DD2_SkeletonHurt, Projectile.Center);

            if (Projectile.owner == Main.myPlayer)
            {
                for (int i = 0; i < 3; i++)
                {
                    int p = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2Circular(12f, 12f), ModContent.ProjectileType<PufferSpray>(), (int)(Projectile.damage * 0.15), Projectile.knockBack, Projectile.owner);
                    Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Bone, Alpha: 100, Scale: 2f);
                    d.noGravity = true;
                    d.velocity *= 5;
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = TextureAssets.Projectile[Projectile.type].Value;
            int num156 = TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;
            SpriteEffects effects = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally; //flipped wrong intentionally

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
            {
                Color color27 = Color.DarkMagenta * Projectile.Opacity * 0.25f;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i] + Main.rand.NextVector2Circular(0.5f, 0.5f);
                float num165 = Projectile.oldRot[i];
                Main.EntitySpriteDraw(texture2D13, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Rectangle?(rectangle), color27, num165, origin2, Projectile.scale - (0.05f * (i - 1)), effects);
            }
            float lightLevel = (lightColor.R + lightColor.G + lightColor.B) / 3f / 200f;
            float strength = lightLevel >= 1f && Projectile.Center.ToTileCoordinates().Y < Main.worldSurface ? 0.33f : 1f;
            for (int j = 0; j < 3; j++)
            {
                Vector2 afterimageOffset = (MathHelper.TwoPi * j / 3f).ToRotationVector2() * (Main.rand.NextFloat(2, 8) * strength);
                Color glowColor = Color.DarkViolet * strength;
                Main.EntitySpriteDraw(texture2D13, Projectile.Center + afterimageOffset - Main.screenPosition, null, glowColor, Projectile.rotation, texture2D13.Size() / 2, Projectile.scale, effects);
            }

            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, effects);
            return false;
        }
    }
}
