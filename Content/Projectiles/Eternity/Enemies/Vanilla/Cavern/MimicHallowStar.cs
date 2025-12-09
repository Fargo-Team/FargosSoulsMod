using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern
{
    public class MimicHallowStar : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.StarCloakStar);

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.StarCloakStar);
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.timeLeft = 300;
            Projectile.ArmorPenetration = 0;
            AIType = ProjectileID.StarCloakStar;
        }

        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
            SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
            for (int num586 = 0; num586 < 10; num586++)
            {
                Dust dust49 = Main.dust[Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Enchanted_Pink, Projectile.velocity.X * 0.1f, Projectile.velocity.Y * 0.1f, 150, Scale: 1.2f)];
            }

            for (int num587 = 0; num587 < 3; num587++)
            {
                Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.position, new Vector2(Projectile.velocity.X * 0.05f, Projectile.velocity.Y * 0.05f), Main.rand.Next(16, 18));
            }
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 0) * Projectile.Opacity;

        //insane fucking vanilla star drawing i refuse to touch
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D value27 = TextureAssets.Projectile[Type].Value;
            Rectangle rectangle7 = new Rectangle(0, 0, value27.Width, value27.Height);
            Vector2 origin13 = rectangle7.Size() / 2f;
            Color color50 = Projectile.GetAlpha(lightColor); //gwa
            Texture2D value28 = TextureAssets.Extra[ExtrasID.FallingStar].Value;
            Rectangle value29 = value28.Frame();
            Vector2 origin14 = new(value29.Width / 2f, 10f);
            _ = Color.White * 0.2f;
            Vector2 vector42 = new(0f, Projectile.gfxOffY);
            Vector2 spinningpoint2 = new(0f, -5f);
            float num195 = (float)Main.timeForVisualEffects / 60f;
            Vector2 vector43 = Projectile.Center + Projectile.velocity;
            float num196 = 1.5f;
            float num197 = 1.1f;
            float num198 = 1.3f;
            Color color51 = Color.Blue * 0.1f;
            Color color52 = Color.White * 0.3f;
            color52.A = 0;
            byte a = 0;
            float num199 = 1f;
            bool flag29 = true;
            float num200 = Projectile.scale + 0.1f;
            Color color53 = new Color(180, 20, 255);
            color51 = color53 * 0.3f;
            color52 = color53 * 0.3f;
            a = 60;
            float num201 = 0.6f;
            num196 -= num201;
            num197 -= num201;
            num198 -= num201;

            Color color55 = color51;
            Color color56 = color51;
            Color color57 = color51;
            if (flag29)
            {
                color55.A = a;
                color56.A = a;
                color57.A = a;
            }

            Main.EntitySpriteDraw(value28, vector43 - Main.screenPosition + vector42 + spinningpoint2.RotatedBy((float)Math.PI * 2f * num195), value29, color55, Projectile.velocity.ToRotation() + (float)Math.PI / 2f, origin14, num196, SpriteEffects.None);
            Main.EntitySpriteDraw(value28, vector43 - Main.screenPosition + vector42 + spinningpoint2.RotatedBy((float)Math.PI * 2f * num195 + (float)Math.PI * 2f / 3f), value29, color56, Projectile.velocity.ToRotation() + (float)Math.PI / 2f, origin14, num197, SpriteEffects.None);
            Main.EntitySpriteDraw(value28, vector43 - Main.screenPosition + vector42 + spinningpoint2.RotatedBy((float)Math.PI * 2f * num195 + 4.1887903f), value29, color57, Projectile.velocity.ToRotation() + (float)Math.PI / 2f, origin14, num198, SpriteEffects.None);
            Vector2 vector44 = Projectile.Center - Projectile.velocity * 0.5f;
            for (float num207 = 0f; num207 < 1f; num207 += 0.5f)
            {
                float num208 = num195 % 0.5f / 0.5f;
                num208 = (num208 + num207) % 1f;
                float num209 = num208 * 2f;
                if (num209 > 1f)
                    num209 = 2f - num209;

                Main.EntitySpriteDraw(value28, vector44 - Main.screenPosition + vector42, value29, color52 * num209, Projectile.velocity.ToRotation() + (float)Math.PI / 2f, origin14, (0.5f + num208 * 0.5f) * num199, SpriteEffects.None);
            }
            SpriteEffects dir = Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Main.EntitySpriteDraw(value27, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), rectangle7, color50, Projectile.rotation, origin13, num200, dir);

            return false;
        }
    }
}
