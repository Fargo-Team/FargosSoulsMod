using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Lifelight
{

    public class LifelightLifeblade : ModProjectile
    {

        private float rotspeed = 0;

        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Lifelight", "EnchantedLifebladeProjectile");

        public static Asset<Texture2D> glowMask;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;

            if (!Main.dedServ)
                glowMask = FargoAssets.GetTexture2D("Content/Items/Weapons/Lifelight", "EnchantedLifebladeProjectile_glow");
        }
        public override void SetDefaults()
        {
            Projectile.width = 54; //actually 56 but it's diagonal
            Projectile.height = 54; //actually 56 but it's diagonal
            Projectile.aiStyle = 0;
            Projectile.hostile = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.scale = 1f;
            Projectile.FargoSouls().DeletionImmuneRank = 1;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) //circular hitbox
        {
            int clampedX = projHitbox.Center.X - targetHitbox.Center.X;
            int clampedY = projHitbox.Center.Y - targetHitbox.Center.Y;

            if (Math.Abs(clampedX) > targetHitbox.Width / 2)
                clampedX = targetHitbox.Width / 2 * Math.Sign(clampedX);
            if (Math.Abs(clampedY) > targetHitbox.Height / 2)
                clampedY = targetHitbox.Height / 2 * Math.Sign(clampedY);

            int dX = projHitbox.Center.X - targetHitbox.Center.X - clampedX;
            int dY = projHitbox.Center.Y - targetHitbox.Center.Y - clampedY;

            return Math.Sqrt(dX * dX + dY * dY) <= Projectile.width / 2;
        }
        public ref float Timer => ref Projectile.ai[0];
        public ref float TargetID => ref Projectile.ai[1];
        public ref float LockedRotation => ref Projectile.ai[2];
        public ref float KillTimer => ref Projectile.localAI[0];
        public override void AI()
        {
            if (Projectile.frameCounter++ >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }

            if (++KillTimer > 1200 || NPC.CountNPCS(ModContent.NPCType<Lifelight>()) < 1) //set to 1200 at end of attack by Lifelight, then fades out
            {
                Projectile.alpha += 17;
                Projectile.hostile = false;
            }
            if (Projectile.alpha >= 240)
            {
                Projectile.Kill();
            }
            const int CycleTime = 105;
            const int DashTime = 30;
            const int TelegraphTime = 35;
            int targetID = (int)TargetID;
            if (!targetID.IsWithinBounds(Main.maxPlayers))
            {
                Projectile.Kill();
                return;
            }
            Player target = Main.player[targetID];
            if (!target.Alive())
            {
                Projectile.Kill();
                return;
            }

            if (Timer < DashTime) // dashing
            {
                Projectile.hostile = true;
                if (Timer < DashTime * 0.7f)
                {
                    rotspeed = 0;
                    Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
                    if (KillTimer > DashTime) // not right after spawn
                    {
                        new SparkParticle(Projectile.Center, -Projectile.velocity * 0.01f, Color.DeepPink, 1, 20, true, Color.Pink).Spawn();
                        Projectile.velocity += Projectile.velocity.SafeNormalize(Vector2.Zero) * 1.8f;

                    }
                }
                else
                {
                    Projectile.velocity *= 0.925f;
                    if (rotspeed < MathHelper.Pi / 10)
                        rotspeed += MathHelper.Pi / 10 / 10;
                    Projectile.rotation += rotspeed;
                }
            }
            else if (Timer < CycleTime - TelegraphTime) // spinning
            {
                Projectile.hostile = false;
                if (Timer == DashTime)
                {
                    LockedRotation = target.DirectionTo(Projectile.Center).ToRotation();
                    LockedRotation += Main.rand.NextFloat(MathHelper.PiOver4 * 0.6f, MathHelper.PiOver2) * (Main.rand.NextBool() ? 1 : -1);
                    Projectile.netUpdate = true;
                }

                if (rotspeed < MathHelper.Pi / 10)
                    rotspeed += MathHelper.Pi / 10 / 10;
                Projectile.rotation += rotspeed;

                Vector2 dir = LockedRotation.ToRotationVector2();
                /*
                List<Projectile> swords = Main.projectile.Where(p => p.TypeAlive(Projectile.type)).ToList();
                int i = swords.IndexOf(Projectile);
                if (swords.Count > 0)
                {
                    i -= swords.Count / 2;
                    i /= swords.Count / 2;
                }
                dir = dir.RotatedBy(MathHelper.PiOver2 * 0.6f * i);
                */
                Vector2 desiredPos = target.Center + dir * 270f;
                Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, desiredPos, Projectile.velocity, 1.4f, 1.4f);
            }
            else // telegraphing new dash
            {
                Projectile.hostile = false;
                Projectile.velocity *= 0.93f;
                rotspeed = 0;
                float desiredRot = Projectile.DirectionTo(target.Center).ToRotation() + MathHelper.PiOver4;
                Projectile.rotation = MathHelper.Lerp(Projectile.rotation, desiredRot, 6f / TelegraphTime);

                int rearbackTime = 25;
                if (CycleTime - Timer < rearbackTime)
                {
                    float modifier = (Timer - (CycleTime - rearbackTime)) / (float)rearbackTime;
                    modifier = 1 - modifier;
                    Projectile.velocity -= Projectile.DirectionTo(target.Center) * 1.2f * modifier;
                }


                //Vector2 desiredPos = target.Center + target.DirectionTo(Projectile.Center) * 300f;
                //Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, desiredPos, Projectile.velocity, 2f, 2f);
            }
            if (Timer >= CycleTime) // dash
            {
                Timer = 0;
                Projectile.velocity = Projectile.DirectionTo(target.Center) * 4;
                SoundEngine.PlaySound(SoundID.Item71 with { Volume = 0.75f }, Projectile.Center);
            }

            Timer += 1f;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (WorldSavingSystem.EternityMode)
                target.AddBuff(ModContent.BuffType<SmiteBuff>(), 60 * 4);
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 100) * Projectile.Opacity;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            int height = Terraria.GameContent.TextureAssets.Projectile[Type].Value.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
            int frame = height * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, frame, texture.Width, height);
            Vector2 origin = rectangle.Size() / 2f;

            Color color = Projectile.GetAlpha(lightColor);

            SpriteEffects effects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            for (float i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i += 0.5f)
            {
                Color afterImageColor = new Color(255, 51, 153) * Projectile.Opacity * 0.5f;
                afterImageColor.A = (byte)(color.A / 2);
                float fade = (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type];
                afterImageColor *= fade * fade;
                int max = (int)i - 1;//Math.Max((int)i - 1, 0);
                if (max < 0)
                    continue;
                float num165 = Projectile.oldRot[max];
                Vector2 center = Vector2.Lerp(Projectile.oldPos[(int)i], Projectile.oldPos[max], 1 - i % 1);
                center += Projectile.Size / 2;
                Main.EntitySpriteDraw(texture, center - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), afterImageColor, num165, origin, Projectile.scale, effects, 0);
            }

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color, Projectile.rotation, origin, Projectile.scale, effects, 0);

            Main.EntitySpriteDraw(glowMask.Value, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(Color.White), Projectile.rotation, origin, Projectile.scale, effects, 0);
            return false;
        }
    }
}
