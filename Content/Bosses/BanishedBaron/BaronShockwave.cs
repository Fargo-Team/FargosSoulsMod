using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Fargowiltas.Common.Configs;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.BanishedBaron
{
    public class BaronShockwave : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;
        public float Radius => 200 * Projectile.scale;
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
            Projectile.scale = 0.925f;

            Projectile.timeLeft = 60 * 5;

            Projectile.Opacity = 0f;

            Projectile.hide = true;
        }
        public ref float Telegraph => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];
        public override void AI()
        {
            
            int maxspd = 20;
            float scaler = 0.033f;
            float accel = 1.04f;

            if (Projectile.Opacity < 1f)
                Projectile.Opacity += 0.1f;
            else
                Projectile.Opacity = 1f;

            if (Projectile.scale < 8)
                Projectile.scale += scaler;

            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = (int)(Radius * MathF.Sqrt(2));
            Projectile.Center = Projectile.position;

            if (Projectile.velocity.Length() < maxspd)
                Projectile.velocity *= accel;
            else
                Projectile.velocity = Projectile.velocity.ClampLength(0, maxspd);

        }

        public override bool CanHitPlayer(Player target)
        {
            Vector2 basePos = Projectile.Center - Projectile.velocity.SafeNormalize(Vector2.Zero) * Radius;

            float radius = Radius;
            float visualWidth = MathF.Sqrt(2 * 50 * 50);
            float circumference = radius * MathF.Tau;
            float fraction = visualWidth / circumference;
            float arcWidth = fraction * MathF.Tau * Projectile.scale;
            arcWidth *= 2.2f;

            float rot = FargoSoulsUtil.RotationDifference(Projectile.velocity, basePos.DirectionTo(target.Center));
            rot = Math.Abs(rot);

            if (rot > arcWidth)
                return false;

            if (target.Distance(basePos) < Radius - 20 && target.Distance(basePos) > Radius * 0.75f)
                return base.CanHitPlayer(target);
            return false;
        }
        public override bool? CanDamage()
        {
            return base.CanDamage();
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (!Projectile.owner.IsWithinBounds(Main.maxPlayers))
            {
                Projectile.Kill();
                return false;
            }
            Player player = Main.player[Projectile.owner];
            if (!player.Alive())
            {
                Projectile.Kill();
                return false;
            }
            if (player.whoAmI != Main.myPlayer)
                return false;

            Vector2 auraPos = Projectile.Center - Projectile.velocity.SafeNormalize(Vector2.Zero) * Radius;

            Color darkColor = Color.Blue;
            Color mediumColor = Color.LightBlue;

            if (Projectile.ai[2] ==1)
            {
                darkColor = Color.Gray;
                mediumColor = Color.White;
            }

            float radius = Radius;
            float visualWidth = MathF.Sqrt(2 * 50 * 50);
            float circumference = radius * MathF.Tau;
            float fraction = visualWidth / circumference;
            float arcWidth = fraction * MathF.Tau * Projectile.scale;
            arcWidth *= 3f;

            Vector2 nearbyPosition = Projectile.velocity.SafeNormalize(Vector2.Zero);
            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoAssets.SandyNoise;
            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return false;
            var maxOpacity = Projectile.Opacity;

            ManagedShader innerShader = ShaderManager.GetShader("FargowiltasSouls.BaronShockwave");
            innerShader.TrySetParameter("colorMult", 7.35f);
            innerShader.TrySetParameter("time", Main.GlobalTimeWrappedHourly);
            innerShader.TrySetParameter("radius", radius);
            innerShader.TrySetParameter("anchorPoint", auraPos);
            innerShader.TrySetParameter("screenPosition", Main.screenPosition);
            innerShader.TrySetParameter("screenSize", Main.ScreenSize.ToVector2());
            innerShader.TrySetParameter("nearbyPosition", nearbyPosition);
            innerShader.TrySetParameter("maxOpacity", maxOpacity);
            innerShader.TrySetParameter("darkColor", darkColor.ToVector4());
            innerShader.TrySetParameter("midColor", mediumColor.ToVector4());
            innerShader.TrySetParameter("arcWidth", arcWidth);


            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, innerShader.WrappedEffect, Main.GameViewMatrix.TransformationMatrix);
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