using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.MutantBoss
{
    public class MutantEyeServant : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Bosses.MutantBoss.MutantEyeServant.KEY;

        private bool startedWithVelocity = false;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 7;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            Main.projFrames[Type] = 3;
        }

        public override void SetDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 7;
            Projectile.width = 38;
            Projectile.height = 38;
            Projectile.alpha = 0;
            Projectile.hostile = true;
            Projectile.timeLeft = 600;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = -1;
            CooldownSlot = ImmunityCooldownID.Bosses;

            Projectile.hide = true;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Projectile.timeLeft);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.timeLeft = reader.ReadInt32();
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindProjectiles.Add(index);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            targetHitbox.Y = targetHitbox.Center.Y;
            targetHitbox.Height = Math.Min(targetHitbox.Width, targetHitbox.Height);
            targetHitbox.Y -= targetHitbox.Height / 2;
            return base.Colliding(projHitbox, targetHitbox);
        }

        public override void AI()
        {
            Vector2 ringCenter = new Vector2(Projectile.ai[1], Projectile.ai[2]);

            float modifier = (180f - Projectile.timeLeft + 90) / 180f;
            if (modifier < 0)
                modifier = 0;
            if (modifier > 1)
                modifier = 1;
            //Projectile.rotation += 0.1f + 0.7f * modifier;

            if (--Projectile.ai[1] > -60f && Projectile.ai[1] < 0f) //homing for 1sec, with delay
            {
                Player player = FargoSoulsUtil.PlayerExists(Projectile.ai[0]);
                if (player != null && player.active && !player.dead)
                {
                    Vector2 dist = player.Center - Projectile.Center;
                    dist.Normalize();
                    dist *= 12f;
                    Projectile.velocity.X = (Projectile.velocity.X * 40 + dist.X) / 41;
                    Projectile.velocity.Y = (Projectile.velocity.Y * 40 + dist.Y) / 41;
                }
                else
                {
                    Projectile.ai[0] = -1f;
                    Projectile.netUpdate = true;
                }
            }
            else if (Projectile.ai[1] < 0f)
            {
                if (Projectile.velocity.Length() < 20f)
                    Projectile.velocity *= 1.005f;
            }

            Projectile.rotation = Projectile.velocity.ToRotation();

            /*
            if (Projectile.timeLeft < 210)
            {
                if (Projectile.velocity == Vector2.Zero)
                {
                    Projectile.velocity = Projectile.ai[0].ToRotationVector2();
                    Projectile.netUpdate = true;
                }
                Projectile.velocity *= 1.03f;
            }
            else if (Projectile.velocity.LengthSquared() > 0.01f)
            {
                startedWithVelocity = true;
                Projectile.rotation = (ringCenter - Projectile.Center).ToRotation();
                Projectile.velocity *= 0.93f;
                if (Projectile.velocity.LengthSquared() < 0.04f)
                    Projectile.velocity = Vector2.Zero;
            }
            else if (!startedWithVelocity) // Supposed to give them slight angular velocity when spawned but I can't get it to work
            {
                Projectile.rotation = (ringCenter - Projectile.Center).ToRotation();
                float mod = (Projectile.timeLeft - 240f) * MathHelper.Pi / 12150f;
                float distFromCenter = Vector2.Distance(ringCenter, Projectile.Center);
                //Projectile.Center = ringCenter + Vector2.UnitX.RotatedBy(Projectile.rotation + MathHelper.Pi + mod) * distFromCenter;
            }
            */

            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= Main.projFrames[Type])
                    Projectile.frame = 0;
            }
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            Rectangle rectangle = tex.Frame(1, Main.projFrames[Type], 0, Projectile.frame);
            Vector2 origin = rectangle.Size() * 0.5f;

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i++)
            {
                Color color27 = Projectile.GetAlpha(lightColor) * ((float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type]);
                Vector2 trailPos = Projectile.oldPos[i] + Projectile.Size * 0.5f;
                float trailRot = Projectile.oldRot[i];
                Main.EntitySpriteDraw(tex, trailPos - Main.screenPosition, rectangle, color27, trailRot, origin, Projectile.scale, SpriteEffects.None);
            }

            if (Projectile.ai[1] < -0f)
            {

                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                for (int j = 0; j < 12; j++)
                {
                    Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12).ToRotationVector2() * Main.rand.NextFloat(5f);
                    float lerper = Utils.GetLerpValue(Projectile.ai[1], -0f, -25f, true);
                    Color glowColor = (Color.Cyan) * lerper;

                    Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition + afterimageOffset, rectangle, glowColor, Projectile.rotation, origin, Projectile.scale, SpriteEffects.None);
                }
                Main.spriteBatch.ResetToDefault();
            }
            Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, rectangle, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, SpriteEffects.None);
            return false;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<CurseoftheMoonBuff>(), 240);
            if (ModeHandler.EternityMode)
                target.AddBuff(ModContent.BuffType<MutantFangBuff>(), 180);
        }
    }
}