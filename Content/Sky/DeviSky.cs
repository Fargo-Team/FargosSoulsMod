using FargowiltasSouls.Content.Bosses.DeviBoss;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Effects;
using Terraria.Graphics.Light;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Sky
{
    public class DeviSky : CustomSky
    {
        private bool isActive = false;
        private float intensity = 0f;
        private Asset<Texture2D> Texture_Public;
        public Asset<Texture2D> Texture_Light;
        public Asset<Texture2D> Texture_Beam;

        public override void OnLoad()
        {
            base.OnLoad();

            const string path = "FargowiltasSouls/Content/Sky/DeviSky";
            Texture_Public = ModContent.Request<Texture2D>(path + "_Public");
            Texture_Light = ModContent.Request<Texture2D>(path + "_Light");
            Texture_Beam = ModContent.Request<Texture2D>(path + "_Beam");
        }


        #region Abstract overrides
        public override void Activate(Vector2 position, params object[] args) => isActive = true;
        public override void Deactivate(params object[] args) => isActive = false;
        public override void Reset() => isActive = false;
        public override bool IsActive() => isActive;
        #endregion

        #region Update
        public override float GetCloudAlpha() => 1f - intensity;
        public override Color OnTileColor(Color inColor) => base.OnTileColor(inColor); // Color.Lerp(inColor, Color.Black, intensity - 0.2f);

        public override void Update(GameTime gameTime)
        {
            const float increment = 0.01f;
            if (Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.deviBoss, ModContent.NPCType<DeviBoss>()))
            {
                intensity += increment;
                if (intensity > 1f)
                {
                    intensity = 1f;
                }
            }
            else
            {
                intensity -= increment;
                if (intensity < 0f)
                {
                    intensity = 0f;
                    Deactivate();
                }
            }
        }
        #endregion

        private float SurfaceDistance()
        {
            float baseCoord = (float)Main.worldSurface * 16;
            float playerCoord = Main.LocalPlayer.Center.Y;
            float progressPercent = MathF.Sqrt(baseCoord - playerCoord) / 100;

            if (float.IsNaN(progressPercent)) // fuckass bullshit
                return 0;

            return progressPercent;
        }


        private static WrapperShaderData<ShaderEffect.Sky.DeviSkyShader.Parameters>? Shader;
        private static WrapperShaderData<ShaderEffect.Sky.DeviSkyShader2.Parameters>? Shaderer;
        public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
        {
            if (maxDepth < 0 || minDepth >= 0)
                return;

            Vector2 auraPos = Main.screenPosition + new Vector2(Main.screenWidth / 2, Main.screenHeight * 1.6f);
            float radius = Main.screenWidth * 3f / 2;
            var target = Main.LocalPlayer;
            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoTexture.Noise.SmokyNoise.Asset;
            var maxOpacity = intensity * 1f;

            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return;

            Shaderer ??= ShaderEffect.Sky.DeviSkyShader2.CreateAutoloadPass();

            Shaderer.Parameters.time = Main.GlobalTimeWrappedHourly;
            Shaderer.Parameters.radius = radius;
            Shaderer.Parameters.anchorPoint = auraPos;
            Shaderer.Parameters.screenPosition = Main.screenPosition;
            Shaderer.Parameters.screenSize = Main.ScreenSize.ToVector2();
            Shaderer.Parameters.maxOpacity = maxOpacity;

            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, Shaderer.Shader, FargoSoulsUtil.VanillaTransformationMatrix);

            Shaderer.Apply();

            Rectangle rekt = new(0, 0, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, default);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            return;

        }

        public void DrawShaderOld(SpriteBatch spriteBatch, int minDepth, float maxDepth)
        {
            if (maxDepth < 0 || minDepth >= 0)
                return;
            Lighting.Mode = LightMode.Color;
            Vector2 anchorPoint = Vector2.Zero;
            int devi = EModeGlobalNPC.deviBoss;
            if (Main.IsNPCActiveAndOneOfTypes(devi, ModContent.NPCType<DeviBoss>()))
            {
                anchorPoint = Main.npc[devi].Center;
            }

            var pixel = TextureAssets.MagicPixel.Value;
            Rectangle rekt = new(0, (int)float.Lerp(-Main.screenHeight, 0, MathF.Pow(intensity, 2)), Main.screenWidth, Main.screenHeight);

            Color color = Color.Lerp(new(97, 34, 36), Color.Black, 0.25f);
            Vector2 screenSize = Main.ScreenSize.ToVector2();
            Vector2 parallax = Main.screenPosition / screenSize;

            Shader ??= ShaderEffect.Sky.DeviSkyShader.CreateAutoloadPass();
            Shader.Parameters.zoom = Main.GameViewMatrix.Zoom.X;
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.screenSize = screenSize;
            Shader.Parameters.screenPosition = Main.screenPosition;
            Shader.Parameters.anchorPoint = anchorPoint;

            Shader.Parameters.auraSize = 80;
            Shader.Parameters.parallax = parallax;
            Shader.Parameters.curtainStrength = 200;
            Shader.Parameters.opacity = intensity;
            Shader.Parameters.progress = SurfaceDistance();

            Shader.Parameters.mainColor = color.ToVector4();

            spriteBatch.Draw(pixel, rekt, Color.Black);

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, Shader.Shader, FargoSoulsUtil.VanillaTransformationMatrix);

            Shader.Apply();
            spriteBatch.Draw(pixel, rekt, default);

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, FargoSoulsUtil.VanillaTransformationMatrix);
        }
    }

    public class DeviLightingSystem : ModSystem
    {
        public float progress;
        public bool shouldFillProgress => Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.deviBoss, ModContent.NPCType<DeviBoss>()) && !Main.gameMenu;

        public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor)
        {
            if (!shouldFillProgress && progress <= 0)
                return;

            if (shouldFillProgress)
                progress += 0.05f;
            else
                progress -= 0.05f;
            progress = MathHelper.Clamp(progress, 0, 1);

            if (progress > 0f)
            {
                float backgroundLightingMult = 0.75f;
                backgroundColor.R = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.R, Color.White.R * backgroundLightingMult, progress);
                backgroundColor.G = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.G, Color.White.G * backgroundLightingMult, progress);
                backgroundColor.B = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.B, Color.White.B * backgroundLightingMult, progress);

                float tileBrightness = 170f;
                tileColor.R = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.R, tileBrightness, progress);
                tileColor.G = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.G, tileBrightness, progress);
                tileColor.B = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.B, tileBrightness, progress);
            }
        }
    }
}