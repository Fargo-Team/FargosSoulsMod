using System;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Shadow
{
    public class ShadowNinjaStar : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Accessories.Souls.NinjaShuriken.KEY;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 16;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.timeLeft = 180;
            Projectile.scale = 2f;
            Projectile.alpha = 255;

            CooldownSlot = ImmunityCooldownID.Bosses;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0)
            {
                Projectile.rotation = Main.rand.NextFloat((float)Math.PI / 2);
                Projectile.direction = Projectile.spriteDirection = Main.rand.NextBool() ? 1 : -1;
                SoundEngine.PlaySound(SoundID.Item8, Projectile.Center);
            }

            if (++Projectile.localAI[0] < 160)
            {
                Projectile.velocity *= 1.025f;
            }

            if (Projectile.ai[0] == 0)
            {
                if (Projectile.localAI[0] == 140)
                    Projectile.Kill();
            }
            else
            {
                if (Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.championBoss, ModContent.NPCType<ShadowChampion>())
                    && Main.npc[EModeGlobalNPC.championBoss].HasValidTarget) //home
                {
                    float rotation = Projectile.velocity.ToRotation();
                    Vector2 vel = Main.player[Main.npc[EModeGlobalNPC.championBoss].target].Center - Projectile.Center;
                    float targetAngle = vel.ToRotation();
                    Projectile.velocity = new Vector2(Projectile.velocity.Length(), 0f).RotatedBy(rotation.AngleLerp(targetAngle, 0.035f));
                }
            }

            Projectile.rotation += Projectile.velocity.Length() * 0.015f * Math.Sign(Projectile.velocity.X);
            Projectile.alpha -= 20;
            if (Projectile.alpha < 100)
                Projectile.alpha = 100;
        }

        public override void OnKill(int timeLeft)
        {
            if (FargoSoulsUtil.HostCheck && Projectile.ai[0] == 0)
            {
                for (int i = -1; i <= 1; i++)
                {
                    Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, Projectile.velocity.RotatedBy(MathHelper.ToRadians(45) * i),
                        Projectile.type, (int)(Projectile.damage / 3.0 * 4.0), 0f, Projectile.owner, 1);
                }
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (ModeHandler.EternityMode)
                target.AddBuff(ModContent.BuffType<MarkedforDeathBuff>(), 600);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = TextureAssets.Projectile[Type].Value;
            Rectangle frame = Projectile.GetDefaultFrame();
            SpriteEffects dir = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i++)
            {
                Color c = Color.DarkViolet * 0.75f * 0.5f * Projectile.Opacity;
                c *= (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type];
                float scale = Projectile.scale * (ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type] * 1.2f;
                SpriteEffects olddir = Projectile.oldSpriteDirection[i] > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                Main.EntitySpriteDraw(t, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), frame, c, Projectile.oldRot[i], frame.Size() / 2, scale, olddir);
            }

            for (int j = 0; j < 3; j++)
            {
                Vector2 afterimageOffset = (MathHelper.TwoPi * j / 3f).ToRotationVector2() * (Main.rand.NextFloat(2, 8));
                Color glowColor = Color.Lerp(Color.DarkViolet, Color.Black, 0.985f) * Projectile.alpha;
                Main.EntitySpriteDraw(t, Projectile.Center + afterimageOffset - Main.screenPosition, null, glowColor, Projectile.rotation, t.Size() / 2, Projectile.scale, dir);
            }

            Main.EntitySpriteDraw(t, Projectile.GetDrawPosition(), frame, Projectile.GetAlpha(lightColor), Projectile.rotation, frame.Size() / 2, Projectile.scale, dir);
            return false;
        }
    }
}