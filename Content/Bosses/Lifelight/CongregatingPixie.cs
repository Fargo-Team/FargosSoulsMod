 
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Lifelight
{

    public class CongregatingPixie : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture; //FargoTexture.Content.Bosses.Lifelight.CongregatingPixie.KEY;

        private int rGem = 1;
        public bool home = true;

        public bool homingonPlayer;

        public bool chosenDirection;

        public bool First = true;

        public NPC lifelight;

        public int frameX = 0;

        private int RotDirect = 1;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            //Main.projFrames[Type] = 4;
        }
        public override void SetDefaults()
        {
            Projectile.width = 48;
            Projectile.height = 48;
            Projectile.aiStyle = 0;
            Projectile.hostile = true;
            AIType = ProjectileID.Bullet;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.alpha = 255;
            Projectile.light = 0.5f;
            Projectile.scale = 2f;
        }
        public override bool? CanDamage() => Projectile.ai[0] >= 30f ? base.CanDamage() : false;
        public override void AI()
        {
            if (Projectile.ai[0] > 30 && !First && !lifelight.TypeAlive<Lifelight>())
            {
                Projectile.Kill();
                return;
            }

            if (Projectile.ai[0] == 0)
            {
                Projectile.rotation = Main.rand.Next(100);
                RotDirect = Main.rand.NextBool(2) ? -1 : 1;
                rGem = Main.rand.Next(1, 9);
            }
            Projectile.rotation += 0.2f * RotDirect;

            /*
            if (frameX == 0)
                Projectile.rotation = Projectile.velocity.ToRotation();
            else
                Projectile.rotation = 0;
            */

            /*
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= Main.projFrames[Type])
                    Projectile.frame = 0;
            }
            */

            if (Projectile.alpha > 0)
            {
                Projectile.alpha -= 4;
            }
            if (Projectile.ai[0] > 30f)
            {
                if (First)
                {
                    lifelight = Main.npc[(int)Projectile.ai[1]];
                    if (!lifelight.TypeAlive<Lifelight>())
                    {
                        Projectile.Kill();
                        return;
                    }
                    Projectile.ai[1] = 0;
                    First = false;
                }
                Vector2 vectorToIdlePosition = Projectile.Center;
                float speed = 8f;
                float inertia = 5f;
                if (Projectile.ai[1] <= 1000f)
                {
                    vectorToIdlePosition = lifelight.Center - Projectile.Center;
                    float maxSpeed = 10f;
                    speed = ((Projectile.ai[0] - 30) / 15) * maxSpeed;
                    speed = MathHelper.Clamp(speed, 0, maxSpeed);
                    if (Projectile.ai[1] > 50)
                    {
                        speed = 16f;
                        inertia = 2f;
                    }

                    if (Projectile.Distance(lifelight.Center) <= 250)
                        frameX = 1;
                }
                else
                {
                    if (lifelight.HasPlayerTarget)
                    {
                        Player Player = Main.player[lifelight.target];
                        vectorToIdlePosition = Player.Center - Projectile.Center;
                    }
                    speed = 12f;
                    homingonPlayer = true;
                    frameX = 0;
                    home = false;
                }
                float num = vectorToIdlePosition.Length();
                if (homingonPlayer)
                {
                    home = false;
                }
                if (num < 20f)
                {
                    Projectile.ai[1] += 1f;
                    Projectile.velocity = (lifelight.Center - Projectile.Center) * 1f;
                }
                if (num > 20f && home)
                {
                    vectorToIdlePosition.Normalize();
                    vectorToIdlePosition *= speed;
                    Projectile.velocity = (Projectile.velocity * (inertia - 1f) + vectorToIdlePosition) / inertia;
                }
                else if (Projectile.velocity == Vector2.Zero)
                {
                    Projectile.velocity.X = -0.15f;
                    Projectile.velocity.Y = -0.05f;
                }
                if (!home && homingonPlayer && !chosenDirection)
                {
                    if (!WorldSavingSystem.EternityMode)
                        Projectile.Kill();
                    vectorToIdlePosition.Normalize();
                    float amplitude = 0.6f;
                    if (!WorldSavingSystem.EternityMode)
                        amplitude = 1f;
                    vectorToIdlePosition = vectorToIdlePosition.RotatedBy(MathF.Sin(MathF.PI * Projectile.ai[2] * 0.16f) * amplitude);
                    vectorToIdlePosition *= 15;
                    Projectile.velocity = vectorToIdlePosition;
                    chosenDirection = true;
                    SoundEngine.PlaySound(SoundID.DD2_WitherBeastCrystalImpact, Projectile.Center);
                }

            }
            if (Projectile.ai[0] > 600f)
            {
                Projectile.Kill();
            }
            Projectile.ai[0] += 1f;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (WorldSavingSystem.EternityMode)
                target.AddBuff(ModContent.BuffType<SmiteBuff>(), 60 * 4);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            AtlasTexture texture = AtlasManager.GetTexture($"FargowiltasSouls.ShardGem{rGem}");
            int height = texture.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            Rectangle rectangle = new(0, height * Projectile.frame, texture.Width, height);
            Vector2 origin2 = rectangle.Size() / 2f;
            /*
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle rectangle = new(68 * frameX, 50 * Projectile.frame, 68, 50);
            Vector2 origin2 = rectangle.Size() / 2f;
            */

            Color color26 = lightColor;
            color26 = Projectile.GetAlpha(color26);

            SpriteEffects effects = Projectile.direction > 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically;
            if (frameX == 1)
                effects = SpriteEffects.None;

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
            {
                Color color27 = Color.Pink * Projectile.Opacity * 0.5f;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Utilities.Draw(Main.spriteBatch, texture, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, new Vector2(Projectile.scale), effects);
                //Main.EntitySpriteDraw(texture, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), rectangle, color27, num165, origin2, new Vector2(Projectile.scale), effects);
            }

            //Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), rectangle, Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, new Vector2(Projectile.scale), effects);
            Utilities.Draw(Main.spriteBatch, texture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, new Vector2(Projectile.scale), effects);
            return false;
        }
    }
}
