using Fargowiltas.Common.Configs;
using FargowiltasSouls.Assets.Particles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.QueenBee
{
    public class HiveField : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Noise", "SmokyNoise");
        public ref float Fade => ref Projectile.ai[0];
        public ref float AlphaFade => ref Projectile.ai[1];
        public override void SetDefaults()
        {
            Projectile.width = 180;
            Projectile.height = 180;
            Projectile.friendly = false;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
        }
        public override bool? CanDamage() => false;
        public override void AI()
        {
            float distance = Vector2.Distance(Main.player[Projectile.owner].Center, Projectile.Center);
            if (distance > 4000)
            {
                Projectile.Kill();
            }
            if (Fade > 0)
                Fade -= 1f;

            if (AlphaFade > -0.9f)
                AlphaFade -= 0.01f;
        }
        private static Core.WrapperShaderData<ShaderEffect.HiveFieldShader.Parameters> Shader;
        public override void Load()
        {
            Shader ??= ShaderEffect.HiveFieldShader.CreateAutoloadPass();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 auraPos = Projectile.Center;
            float radius = 200;
            var target = Main.LocalPlayer;
            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoAssets.SmokyNoise;
            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return false;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            Shader.Parameters.time = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.radius = 0;
            Shader.Parameters.screenPosition = Main.screenPosition;
            Shader.Parameters.screenSize = Main.ScreenSize.ToVector2();
            Shader.Parameters.anchorPoint = auraPos;
            Shader.Parameters.entityPosition = target.Center;
            Shader.Parameters.FadeDuration = Fade;
            Shader.Parameters.RingSoftness = 1.5f;
            Shader.Parameters.MaxRadius = radius;
            Shader.Parameters.worldLight = lightColor.ToVector4();
            Shader.Parameters.alphaFade = AlphaFade;

            Shader.Apply();
            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            return false;
        }

    }
}
