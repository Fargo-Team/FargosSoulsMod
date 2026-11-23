using System;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Content.Buffs.Eternity;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Shadow
{
    public class ShadowOrbProjectile : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Accessories.Souls.ShadowBolt.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;
            ProjectileID.Sets.TrailCacheLength[Type] = 7;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.timeLeft = 45;

            CooldownSlot = ImmunityCooldownID.Bosses;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.scale = 0f;
            Projectile.penetrate = -1;
        }

        public override void AI()
        {
            Projectile.spriteDirection = Projectile.direction = Math.Sign(Projectile.velocity.X);
            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.Animate(4);

            if (Projectile.scale < 2f)
            {
                Projectile.scale += 0.2f;
                Projectile.Resize((int)(20 * Projectile.scale), (int)(20 * Projectile.scale));
            }
            else for (int i = 0; i < 2; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, Alpha: 100, Scale: 2f);
                d.noGravity = true;
                d.position = Vector2.Lerp(Projectile.Center, d.position, 0.5f);
                d.velocity -= Projectile.velocity;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<ShadowflameBuff>(), 300);
        }

        public override void OnKill(int timeLeft)
        {
            if (FargoSoulsUtil.HostCheck)
            {
                for (int i = 0; i < 8; i++)
                {
                    Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, Vector2.Normalize(Projectile.velocity).RotatedBy(Math.PI / 4 * i),
                        ModContent.ProjectileType<ShadowNinjaStar>(), Projectile.damage, 0f, Main.myPlayer);
                }
            }

            SoundEngine.PlaySound(FargosSoundRegistry.ShurikenGenerate, Projectile.Center);
            SoundEngine.PlaySound(SoundID.Item104, Projectile.Center);
            SoundEngine.PlaySound(FargosSoundRegistry.ShurikenThrow, Projectile.Center);

            int max = 50;
            for (int i = 0; i < max; i++)
            {
                if (i % 6 != 0)
                {
                    Dust s = Dust.NewDustPerfect(Projectile.Center, DustID.Shadowflame, Scale: 3f + Main.rand.NextFloat() * 0.5f);
                    s.velocity = (Vector2.UnitY.RotatedBy(MathHelper.TwoPi / max * i) * Projectile.width / Main.rand.NextFloat(2f, 3f)).RotatedBy(Projectile.rotation);
                    s.noGravity = true;
                    s.fadeIn = 1.5f + Main.rand.NextFloat() * 0.5f;
                }

                if (i % 5 == 0)
                {
                    Dust r = Dust.NewDustPerfect(Projectile.Center, DustID.FireworksRGB, newColor: Color.PaleVioletRed, Scale: 2f - Main.rand.NextFloat() * 0.3f);
                    r.velocity = (Vector2.UnitY.RotatedBy(MathHelper.TwoPi / max * i) * Projectile.width / Main.rand.NextFloat(3f, 4f)).RotatedBy(Projectile.rotation);
                    r.velocity.Y -= 1.5f;
                    r.fadeIn = 1f + Main.rand.NextFloat() * 0.3f;
                }
            }
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = TextureAssets.Projectile[Type].Value;
            Vector2 offset = Projectile.velocity.ToRotation().ToRotationVector2() * t.Width / 2;
            Rectangle frame = Projectile.GetDefaultFrame();
            SpriteEffects dir = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i++)
            {
                Color c = Color.Lerp(Color.Purple, Color.DarkRed, (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type]) * 0.75f * 0.5f * Projectile.Opacity;
                c *= (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type];
                float scale = Projectile.scale * (ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type] * 1.2f;
                SpriteEffects olddir = Projectile.oldSpriteDirection[i] > 0 ? SpriteEffects.None : SpriteEffects.FlipVertically;
                Main.EntitySpriteDraw(t, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY) - offset, frame, c, Projectile.oldRot[i], frame.Size() / 2, scale, olddir);
            }

            Main.EntitySpriteDraw(t, Projectile.GetDrawPosition() - offset, frame, Projectile.GetAlpha(lightColor), Projectile.rotation, frame.Size() / 2, Projectile.scale, dir);
            return false;
        }
    }
}