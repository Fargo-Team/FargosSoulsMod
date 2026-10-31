using FargowiltasSouls.Content.Bosses.DeviBoss;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using Luminance.Core.Graphics;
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
        public override Color OnTileColor(Color inColor) => Color.Lerp(inColor, Color.Black, intensity - 0.2f);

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


        private static WrapperShaderData<ShaderEffect.Sky.DeviSkyShader.Parameters> Shader;
        public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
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
            
            Main.spriteBatch.Draw(pixel, rekt, Color.Black);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, Shader.Shader, FargoSoulsUtil.VanillaTransformationMatrix);

            Shader.Apply();
            Main.spriteBatch.Draw(pixel, rekt, default);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, FargoSoulsUtil.VanillaTransformationMatrix);

            //DrawPublic(spriteBatch);
        }

        private void DrawPublic(SpriteBatch spriteBatch)
        {
            Vector2 screenCenter = Main.screenPosition + (Main.ScreenSize.ToVector2() * 0.5f);

            var texture = Texture_Public.Value;
            Vector2 origin = texture.Size() * 0.5f;
            Rectangle frame = new(0, 0, (int)((texture.Width * 1.5f) + Main.screenWidth), texture.Height);
            Vector2 scale = Vector2.One;

            int amount = 2;
            float[] scalers = [0.2f, 0.125f];
            float[] offsets = [0, -80];
            var c = new Color(11, 11, 11);
            Color[] colors = [c, Color.Black];

            var pixel = TextureAssets.MagicPixel.Value;

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointWrap, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.ZoomMatrix);

            for (int i = amount - 1; i > -1; i--)
            {
                Vector2 position = new
                (
                    -screenCenter.X * scalers[i] % texture.Width,
                    float.Lerp(Main.screenHeight * 0.1f + offsets[i], Main.screenHeight * 2 + offsets[i] * 0.5f, SurfaceDistance())
                );

                spriteBatch.Draw(pixel, new Rectangle((int)position.X, (int)position.Y, (int)(texture.Width * 1.5f) + Main.screenWidth, Main.screenHeight), colors[i]);
                spriteBatch.Draw(texture, position * scale, frame, colors[i], 0, origin, scale, SpriteEffects.None, 0);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, FargoSoulsUtil.VanillaTransformationMatrix);
        }
    }
}