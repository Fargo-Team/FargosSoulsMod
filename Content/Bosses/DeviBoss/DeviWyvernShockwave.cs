using FargowiltasSouls.Content.Buffs.Eternity;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.DeviBoss
{
    public class DeviWyvernShockwave : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;
        public float Radius => 120f * Projectile.scale;
        public float VisualWidth => MathF.Sqrt(2 * 45 * 45);
        public override void SetDefaults()
        {
            Projectile.netImportant = true;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.width = 180;
            Projectile.height = 180;
            Projectile.scale = 0.895f;

            Projectile.timeLeft = 60 * 5;

            Projectile.Opacity = 0f;

            Projectile.hide = false;
        }
        public ref float Telegraph => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];
        public ref float whoAmI => ref Projectile.ai[2];
        public override void AI()
        {
            int maxspd = 38;
            float scaler = 0.01f;
            float accel = 1.08f;

            if (Projectile.Opacity < 1f)
                Projectile.Opacity += 0.1f;
            else
            {
                Projectile.Opacity = 1f;
                if (Projectile.timeLeft <= 30)
                {
                    Projectile.Opacity = MathHelper.Lerp(0f, 1f, Projectile.timeLeft / 30f);
                }
            }

            if (Projectile.scale < 1.4f)
                Projectile.scale += scaler;

            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = (int)(Radius * MathF.Sqrt(2));
            Projectile.Center = Projectile.position;

            if (Projectile.velocity.Length() < maxspd)
                Projectile.velocity *= accel;
            else
                Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitY) * MathHelper.Clamp(Projectile.velocity.Length(), 0, maxspd);

        }

        public override bool CanHitPlayer(Player target)
        {
            Vector2 basePos = Projectile.Center - Projectile.velocity.SafeNormalize(Vector2.Zero) * Radius;

            float radius = Radius;
            float visualWidth = VisualWidth;
            float circumference = radius * MathF.Tau;
            float fraction = visualWidth / circumference;
            float arcWidth = fraction * MathF.Tau * Projectile.scale;
            arcWidth *= 2.2f;

            float rot = FargoSoulsUtil.RotationDifference(Projectile.velocity, basePos.DirectionTo(target.Center));
            rot = Math.Abs(rot);

            if (rot > arcWidth)
                return false;

            if (target.Distance(basePos) < Radius && target.Distance(basePos) > Radius * 0.5f)
            {
                return base.CanHitPlayer(target);
            }
            return false;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<ClippedWingsBuff>(), 180);
        }
        private static Core.WrapperShaderData<ShaderEffect.BaronShockwave.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            Color darkColor = Color.Gray;
            Color mediumColor = Color.White;

            float radius = Radius;
            radius *= Projectile.Opacity;

            Vector2 auraPos = Projectile.Center - Projectile.velocity.SafeNormalize(Vector2.Zero) * radius;

            float visualWidth = VisualWidth;
            float circumference = radius * MathF.Tau;
            float fraction = visualWidth / circumference;
            float arcWidth = fraction * MathF.Tau * Projectile.scale;
            arcWidth *= 3f;
            arcWidth *= Projectile.Opacity;

            Vector2 nearbyPosition = Projectile.velocity.SafeNormalize(Vector2.Zero);
            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoTexture.Noise.SandyNoise.Asset;
            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return false;
            var maxOpacity = Projectile.Opacity;

            Shader ??= ShaderEffect.BaronShockwave.CreateAutoloadPass();

            Shader.Parameters.time = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.radius = radius;
            Shader.Parameters.anchorPoint = auraPos;
            Shader.Parameters.screenPosition = Main.screenPosition;
            Shader.Parameters.screenSize = Main.ScreenSize.ToVector2();
            Shader.Parameters.nearbyPosition = nearbyPosition;
            Shader.Parameters.maxOpacity = maxOpacity;
            Shader.Parameters.darkColor = darkColor.ToVector4();
            Shader.Parameters.midColor = mediumColor.ToVector4();
            Shader.Parameters.arcWidth = arcWidth;

            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, Shader.Shader, Main.GameViewMatrix.TransformationMatrix);

            Shader.Apply();

            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            Main.spriteBatch.End();
            //Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, outerShader.WrappedEffect, Main.GameViewMatrix.TransformationMatrix);
            //Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            //Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            return false;
        }
    }
}