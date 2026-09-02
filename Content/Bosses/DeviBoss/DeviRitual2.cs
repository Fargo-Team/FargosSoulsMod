using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Sky;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.DeviBoss
{
    public class DeviRitual2 : ModProjectile
    {
        private const float PI = (float)Math.PI;
        private const float rotationPerTick = PI / 57f;
        private const float threshold = 150;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            NPC npc = FargoSoulsUtil.NPCExists(Projectile.ai[1], ModContent.NPCType<DeviBoss>());
            if (npc != null)
            {
                Lighting.AddLight(Projectile.Center, Color.White.ToVector3());
                Projectile.alpha -= 2;
                if (Projectile.alpha < 0)
                    Projectile.alpha = 0;

                /*float distance = threshold * Projectile.scale / 2f;
                for (int i = 0; i < 30; i++)
                {
                    Vector2 offset = new Vector2();
                    double angle = Main.rand.NextDouble() * 2d * Math.PI;
                    offset.X += (float)(Math.Sin(angle) * distance);
                    offset.Y += (float)(Math.Cos(angle) * distance);
                    Dust dust = Main.dust[Dust.NewDust(
                        Main.npc[ai1].Center + offset - new Vector2(4, 4), 0, 0,
                        86, 0, 0, 100, Color.White, 1f)];
                    dust.velocity = Main.npc[ai1].velocity;
                    dust.noGravity = true;
                }*/

                Projectile.Center = npc.Center;
            }
            else
            {
                Projectile.velocity = Vector2.Zero;
                Projectile.alpha += 2;
                if (Projectile.alpha > 255)
                {
                    Projectile.Kill();
                    return;
                }
            }

            Projectile.timeLeft = 2;
            Projectile.scale = 1f - Projectile.alpha / 255f;
            Projectile.ai[0] -= rotationPerTick;
            if (Projectile.ai[0] < -PI)
            {
                Projectile.ai[0] += 2f * PI;
                Projectile.netUpdate = true;
            }

            //Projectile.rotation += 0.5f;
        }

        public override bool? CanDamage()
        {
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            Color color26 = Projectile.GetAlpha(lightColor);

            for (int x = 0; x < 9; x++)
            {
                Vector2 drawOffset = new Vector2(threshold / (Main.getGoodWorld ? 2 : 1) * Projectile.scale / 2f, 0f).RotatedBy(Projectile.ai[0]);
                float rotation = 2f * PI / 9f * x;
                drawOffset = drawOffset.RotatedBy(rotation);
                //Main.EntitySpriteDraw(texture2D13, Projectile.Center + drawOffset - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color26, rotation + Projectile.ai[0] + (float)Math.PI / 2, origin2, Projectile.scale, SpriteEffects.None, 0);
            }

            /*
            Color color = Color.White;

            float offset = 300;
            float topPos = Main.screenPosition.Y - offset;
            int minRadius = 1100;

            float radius = Projectile.Center.Y - topPos;
            if (radius < 0)
                return false;
            if (radius < minRadius)
            {
                radius = minRadius;
                topPos = Projectile.Center.Y - radius;
            }
            topPos += offset;
            Vector2 pos = new(Projectile.Center.X, topPos);
            float arcAngle = Vector2.UnitY.ToRotation();
            float arcWidth = MathF.PI * 0.04f;

            var blackTile = TextureAssets.MagicPixel;
            var noise = FargoAssets.Techno1Noise;
            if (!blackTile.IsLoaded || !noise.IsLoaded)
            {
                return false;
            }
            float maxOpacity = 0.5f;

            ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.DeviMedusaTelegraph");
            shader.TrySetParameter("colorMult", 7.35f);
            shader.TrySetParameter("time", Main.GlobalTimeWrappedHourly);
            shader.TrySetParameter("radius", radius);
            shader.TrySetParameter("arcAngle", arcAngle.ToRotationVector2());
            shader.TrySetParameter("arcWidth", arcWidth);
            shader.TrySetParameter("anchorPoint", pos);
            shader.TrySetParameter("screenPosition", Main.screenPosition);
            shader.TrySetParameter("screenSize", Main.ScreenSize.ToVector2());
            shader.TrySetParameter("maxOpacity", maxOpacity);
            shader.TrySetParameter("color", color.ToVector4());

            Main.spriteBatch.GraphicsDevice.Textures[1] = noise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, shader.WrappedEffect, Main.GameViewMatrix.TransformationMatrix);
            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            */
            return false;
        }

        void DrawLightBeam(SpriteBatch spriteBatch, Vector2 position)
        {
            DeviSky sky = (DeviSky)SkyManager.Instance["FargowiltasSouls:DeviSky"];
            if (!sky.IsLoaded)
                return;

            Color color = Color.White;

            var texture = sky.Texture_Light.Value;
            Vector2 origin = texture.Size() * 0.5f;

            spriteBatch.Draw(texture, position, null, color, 0, origin, 1, SpriteEffects.None, 0);

            texture = sky.Texture_Beam.Value;
            origin = texture.Size() * 0.5f;
            origin.Y += texture.Height * 0.5f;

            Vector2 endPos = Main.screenPosition + Vector2.UnitX * Main.screenWidth;
            Vector2 scale = new Vector2(10, Vector2.Distance(position, endPos)) / texture.Size() * 0.5f;
            float rotation = endPos.DirectionFrom(position).ToRotation();

            spriteBatch.Draw(texture, position, null, color, (Main.LocalPlayer.Center - position).SafeNormalize(Vector2.Zero).ToRotation() + float.Pi, origin, 1, SpriteEffects.None, 0);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity;
        }
    }
}