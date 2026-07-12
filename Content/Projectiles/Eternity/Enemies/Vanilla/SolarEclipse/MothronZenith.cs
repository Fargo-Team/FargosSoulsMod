using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.SolarEclipse
{
    public class MothronZenith : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Eternity/Enemies/Vanilla/SolarEclipse", Name);
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 11;
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
            Projectile.alpha = 255;
            Projectile.scale = 1f;

            Projectile.hide = true;

            //CooldownSlot = ImmunityCooldownID.Bosses;
        }

        public override bool? CanDamage()
        {
            if (Projectile.alpha > 0)
                return false;

            return base.CanDamage();
        }

        public override bool CanHitPlayer(Player target)
        {
            return base.CanHitPlayer(target);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (projHitbox.Intersects(targetHitbox))
                return true;

            float length;
            switch (Projectile.frame)
            {
                case 0: length = 56; break; //zenith
                case 1: length = 40; break; //bee keeper
                case 2: length = 54; break; //horsemans
                case 3: length = 50; break; //influx waver
                case 4: length = 44; break; //seedler
                case 5: length = 56; break; //meowmere
                case 6: length = 50; break; //star wrath
                case 7: length = 32; break; //copper shortsword
                case 8: length = 34; break; //starfury
                case 9: length = 46; break; //terrablade
                case 10: length = 34; break; //enchanted sword
                default: goto case 0;
            }
            length = (float)Math.Sqrt(2 * length * length);
            length *= 0.8f;

            float dummy = 0f;
            Vector2 offset = length / 2 * Projectile.scale * Projectile.rotation.ToRotationVector2();
            Vector2 end = Projectile.Center - offset;
            Vector2 tip = Projectile.Center + offset;

            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), end, tip, 8f * Projectile.scale, ref dummy))
                return true;

            return false;
        }

        private int dustTimer;

        public override void AI()
        {
            const int startup = 100;

            if (Projectile.localAI[0] == 0)
            {
                Projectile.localAI[0] = 1;
                Projectile.localAI[1] = Projectile.velocity.Length() / startup;

                Projectile.hide = false;
                Projectile.rotation = 2f * Main.rand.NextFloat(MathHelper.TwoPi) * (Main.rand.NextBool() ? -1 : 1);
                Projectile.frame = Main.rand.Next(Main.projFrames[Type]);
            }

            if (++dustTimer == 15)
            {
                MakeDust(Projectile.velocity);
                SoundEngine.PlaySound(SoundID.Item71, Projectile.Center);
            }

            if (Projectile.ai[0] == -1) //fly forward
            {
                if (++Projectile.localAI[0] <= startup)
                {
                    Projectile.velocity = (Projectile.velocity.Length() - Projectile.localAI[1]) * Vector2.Normalize(Projectile.velocity);

                    Projectile.rotation = MathHelper.Lerp(Projectile.rotation, Projectile.ai[1] > 0 ? 0 : MathHelper.Pi, 0.05f);
                    Projectile.spriteDirection = (int)Projectile.ai[1];

                    if (Projectile.localAI[0] == startup)
                        SoundEngine.PlaySound(SoundID.Item71, Projectile.Center);
                }
                else
                {
                    Projectile.velocity = 36f * Projectile.ai[1] * Vector2.UnitX;
                    Projectile.rotation = Projectile.velocity.ToRotation();
                }
            }
            else //hover around mothron
            {
                NPC npc = FargoSoulsUtil.NPCExists(Projectile.ai[0], NPCID.Mothron);
                if (npc == null || npc.ai[0] < 3f && dustTimer > 15)
                {
                    Projectile.Kill();
                    return;
                }
                else
                {
                    Projectile.timeLeft++;

                    const float rotationPerTick = MathHelper.TwoPi / 60f;

                    Projectile.spriteDirection = Math.Sign(Projectile.ai[1]);
                    Projectile.ai[1] += rotationPerTick * Projectile.spriteDirection;
                    Projectile.rotation = Projectile.ai[1];

                    float distance = 120;
                    if (Projectile.spriteDirection < 0)
                        distance *= 2;
                    Projectile.Center = npc.Center + distance * Projectile.ai[1].ToRotationVector2();

                    if (npc.ai[0] < 4f)
                        Projectile.alpha -= 4;
                }
            }

            Projectile.alpha -= 4;
            if (Projectile.alpha < 0)
                Projectile.alpha = 0;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity;
        }

        public override void OnKill(int timeLeft)
        {
            if (dustTimer >= 15)
            {
                MakeDust(Vector2.Zero);
                SoundEngine.PlaySound(SoundID.NPCDeath52, Projectile.Center);
            }
        }

        private void MakeDust(Vector2 vel)
        {
            /*for (int i = 0; i < 10; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GemDiamond, 0f, 0f, 0, SwordColor, 2.5f);
                Main.dust[d].noGravity = true;
                Main.dust[d].velocity -= vel;
            }*/

            for (int i = 0; i < Main.rand.Next(1, 4); i++)
            {
                Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.FireworksRGB, null, 100, Color.Lerp(SwordColor, Color.White, Main.rand.NextFloat() * 0.3f));
                dust.scale = 0.4f;
                dust.fadeIn = 0.4f + Main.rand.NextFloat() * 0.3f;
                dust.noGravity = true;
                dust.velocity += Projectile.rotation.ToRotationVector2() * (3f + Main.rand.NextFloat() * 4f);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Type].Value.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            SpriteEffects effects = Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            float rotationOffset = MathHelper.ToRadians(45) * Projectile.spriteDirection;
            if (Projectile.spriteDirection < 0)
                rotationOffset += MathHelper.Pi;

            Color color26 = SwordColor;
            color26 *= Projectile.Opacity;
            color26.A = 20;

            for (float i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i += 0.25f)
            {
                Color color27 = color26 * 0.5f;
                float fade = (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type];
                color27 *= fade * fade;
                int max0 = (int)i - 1;//Math.Max((int)i - 1, 0);
                if (max0 < 0)
                    continue;
                float num165 = Projectile.oldRot[max0] + rotationOffset;
                Vector2 center = Vector2.Lerp(Projectile.oldPos[(int)i], Projectile.oldPos[max0], 1 - i % 1);
                center += Projectile.Size / 2;
                Main.EntitySpriteDraw(texture2D13, center - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, Projectile.scale, effects, 0);
            }

            //float scale = Projectile.scale * (Main.mouseTextColor / 200f - 0.35f) * 0.3f + 1f;
            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color26, Projectile.rotation + rotationOffset, origin2, Projectile.scale * 1.2f, effects, 0);

            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation + rotationOffset, origin2, Projectile.scale, effects, 0);
            return false;
        }

        private Color SwordColor
        {
            get
            {
                switch (Projectile.frame)
                {
                    case 0: return new(178, 255, 180); //zenith
                    case 1: return Main.OurFavoriteColor; //bee keeper
                    case 2: return new(252, 95, 4); //horsemans
                    case 3: return new(84, 234, 245); //influx waver
                    case 4: return new(143, 215, 29); //seedler
                    case 5: return new(254, 194, 250); //meowmere
                    case 6: return new(237, 63, 133); //star wrath
                    case 7: return new(143, 215, 29); //copper shortsword
                    case 8: return new(236, 62, 192); //starfury
                    case 9: return new(80, 222, 122); //terrablade
                    case 10: return new(91, 158, 232); //enchanted
                    default: goto case 0;
                }
            }
        }
    }
}