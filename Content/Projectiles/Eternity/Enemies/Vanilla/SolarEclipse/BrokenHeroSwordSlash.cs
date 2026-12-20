using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.SolarEclipse
{
    public class BrokenHeroSwordSlash : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 80;
            Projectile.height = 80;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 240;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
        }
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Excalibur;
        public override bool PreDraw(ref Color lightColor)
        {
            void DrawFancy()
            {
                Vector2 vector = Projectile.Center - Main.screenPosition - new Vector2(40, -15).RotatedBy(Projectile.rotation);
                Asset<Texture2D> asset = TextureAssets.Projectile[Projectile.type];
                Rectangle source = asset.Frame(1, 4, 0, 0, 0, 0);
                Rectangle source2 = asset.Frame(1, 4, 0, 3, 0, 0);
                Vector2 origin = source.Size() / 2f;
                float scale = Projectile.scale * 1.1f;
                SpriteEffects effects = (Projectile.ai[0] < 0f) ? SpriteEffects.FlipVertically : SpriteEffects.None;
                float num2 = Projectile.localAI[0] / Projectile.ai[1];
                float num3 = Utils.Remap(num2, 0f, 0.6f, 0f, 1f, true) * Utils.Remap(num2, 0.6f, 1f, 1f, 0f, true);
                float num4 = 0.975f;
                float brightness = Lighting.GetColor(Projectile.Center.ToTileCoordinates()).ToVector3().Length() / (float)Math.Sqrt(3.0);
                brightness = Utils.Remap(brightness, 0.2f, 1f, 0f, 1f, true);
                Color darkYellow = new(180, 160, 60);
                Main.spriteBatch.Draw(asset.Value, vector, source, darkYellow * brightness * num3, Projectile.rotation + Projectile.ai[0] * 0.7853982f * -1f * (1f - num2), origin, scale, effects, 0f);
                Color lightYellow = new(255, 240, 150);
                Color sparkleColor = new(255, 255, 80);

                Color whiteish = Color.White * num3 * 0.5f;
                whiteish.A = (byte)(whiteish.A * (1f - brightness));
                Color color5 = whiteish * brightness * 0.5f;
                color5.G = (byte)(color5.G * brightness);
                color5.B = (byte)(color5.R * (0.25f + brightness * 0.75f));

                Main.spriteBatch.Draw(asset.Value, vector, source, color5 * 0.15f, Projectile.rotation + Projectile.ai[0] * 0.01f, origin, scale, effects, 0f);
                Main.spriteBatch.Draw(asset.Value, vector, source, sparkleColor * brightness * num3 * 0.3f, Projectile.rotation, origin, scale, effects, 0f);
                Main.spriteBatch.Draw(asset.Value, vector, source, lightYellow * brightness * num3 * 0.5f, Projectile.rotation, origin, scale * num4, effects, 0f);
                Main.spriteBatch.Draw(asset.Value, vector, source2, Color.White * 0.6f * num3, Projectile.rotation + Projectile.ai[0] * 0.01f, origin, scale, effects, 0f);
                Main.spriteBatch.Draw(asset.Value, vector, source2, Color.White * 0.5f * num3, Projectile.rotation + Projectile.ai[0] * -0.05f, origin, scale * 0.8f, effects, 0f);
                Main.spriteBatch.Draw(asset.Value, vector, source2, Color.White * 0.4f * num3, Projectile.rotation + Projectile.ai[0] * -0.1f, origin, scale * 0.6f, effects, 0f);
                for (float num5 = 0f; num5 < 8f; num5 += 1f)
                {
                    float num6 = Projectile.rotation + Projectile.ai[0] * num5 * -6.2831855f * 0.025f + Utils.Remap(num2, 0f, 1f, 0f, 0.7853982f, true) * Projectile.ai[0];
                    Vector2 drawpos = vector + num6.ToRotationVector2() * ((float)asset.Width() * 0.5f - 6f) * scale;
                    float num7 = num5 / 9f;
                    Main.DrawPrettyStarSparkle(Projectile.Opacity, 0, drawpos, new Color(255, 255, 255, 0) * num3 * num7, sparkleColor, num2, 0f, 0.5f, 0.5f, 1f, num6, new Vector2(0f, Utils.Remap(num2, 0f, 1f, 3f, 0f, true)) * scale, Vector2.One * scale);
                }
                Vector2 drawpos2 = vector + (Projectile.rotation + Utils.Remap(num2, 0f, 1f, 0f, 0.7853982f, true) * Projectile.ai[0]).ToRotationVector2() * ((float)asset.Width() * 0.5f - 4f) * scale;
                Main.DrawPrettyStarSparkle(Projectile.Opacity, 0, drawpos2, new Color(255, 255, 255, 0) * num3 * 0.5f, sparkleColor, num2, 0f, 0.5f, 0.5f, 1f, 0f, new Vector2(2f, Utils.Remap(num2, 0f, 1f, 4f, 1f, true)) * scale, Vector2.One * scale);
            }
            DrawFancy();
            return false;
        }
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, TorchID.Ichor);
            if (Projectile.timeLeft > 100 && Projectile.localAI[0] < 20) Projectile.localAI[0] += 2;
            if (Projectile.timeLeft < 25) Projectile.localAI[0]--;
            Projectile.ai[1] = 50;
            Projectile.ai[0] = MathHelper.ToRadians(70);
            Projectile.ai[2]++;
            if (Projectile.ai[2] == 1)
            {
                SoundEngine.PlaySound(SoundID.Item60, Projectile.Center);
            }
            if (Projectile.ai[2] < 30)
            {
                Projectile.velocity *= 0.95f;
            }else if (Projectile.velocity.Length() < 20)
            {
                Projectile.velocity *= 1.1f;
            }
            if (Projectile.ai[2] % 2 == 0)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.HallowedWeapons, Alpha: 200);
                d.velocity *= 0.4f;
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.ToRadians(0);
            base.AI();
        }
    }
}
