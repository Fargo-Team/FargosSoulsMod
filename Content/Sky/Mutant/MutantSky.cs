using FargowiltasSouls.Content.Bosses.MutantBoss;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Sky.Mutant
{
    public partial class MutantSky : CustomSky
    {
        #region Abstract override
        public override void Activate(Vector2 position, params object[] args) => isActive = true;
        public override void Deactivate(params object[] args) => isActive = false;
        public override void Reset() => isActive = false;
        public override bool IsActive() => isActive;
        #endregion

        public override void OnLoad()
        {
            Background = ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/Misc/MutantBackground");
        }

        public override float GetCloudAlpha() => 1f - opacity;

        public override Color OnTileColor(Color inColor)
        {
            return inColor;
            //Color skyColor = Color.Lerp(Color.White, drawColor, 0.5f);
            //return Color.Lerp(skyColor, inColor, 1f - opacity);
        }

        #region Update
        private void OnFirstTick()
        {
            drawColor = MainColor;
        }

        public override void Update(GameTime gameTime)
        {
            if (!firstTick)
            {
                firstTick = true;
                OnFirstTick();
            }

            float inc = 0.01f;
            if (ShouldBeActive)
            {
                opacity += inc;
                ActiveUpdate();
            }
            else
            {
                opacity -= inc;

                if (opacity <= 0)
                    Deactivate();
            }

            ClampVariables();
        }

        private void ActiveUpdate()
        {
            if (MutantReal)
            {
                MutantUpdate();
                return;
            }

            if (MonolithReal)
                MonolithUpdate();
        }

        private void MutantUpdate()
        {
            bool noExtraElements = false;
            bool clouds = false;

            float inc = 0.01f;

            if (MutantCheck(out var n))
            {
                bool finalPhase = n.ai[0] < 0;
                mutantLifeIntensity = finalPhase ? 1 : 1 - n.life / (float)n.lifeMax;
            }

            switch (CurrentState)
            {
                case (int)MutantAttacks.FinalSpark:
                    newColor = Color.Cyan;

                    if (MutantBoss.DoingSuperFinalSpark)
                    {
                        noExtraElements = true;
                        newColor = Color.Lerp(Color.Cyan, Color.Black, 0.5f);
                    }
                    break;

                case (int)MutantAttacks.PhaseTransition:
                    newColor = Color.Black;
                    noExtraElements = true;
                    break;

                case (int)MutantAttacks.QueenSlimeReal:
                    newColor = Color.Purple;
                    break;

                case (int)MutantAttacks.RayFans:
                    newColor = Color.Red;
                    break;

                case (int)MutantAttacks.SlimeRain:
                    newColor = Color.Navy;
                    noExtraElements = true;
                    clouds = true;
                    break;

                case (int)MutantAttacks.Empress:
                    newColor = EmpressColor();
                    break;

                default: newColor = MainColor; break;
            }

            bool swap = drawColor != newColor;
            if (swap)
            {
                shouldSwitchColor = true;
                SwitchColor(newColor);
            }

            if (noExtraElements) extraElementsOpacity -= inc;
            else if (!noExtraElements && extraElementsOpacity < 1) extraElementsOpacity += inc;

            if (clouds) darkCloudsOpacity += inc;
            else if (!clouds && darkCloudsOpacity > 0) darkCloudsOpacity -= inc;
        }

        private void MonolithUpdate()
        {
            float inc = 0.01f;
            if (extraElementsOpacity < 1)
                extraElementsOpacity += inc;

            if (mutantLifeIntensity < 1)
            {
                mutantLifeIntensity += inc;
                if (mutantLifeIntensity > 1)
                    mutantLifeIntensity = 1;
            }
        }

        private void ClampVariables()
        {
            opacity = float.Clamp(opacity, 0, 1);
            extraElementsOpacity = float.Clamp(extraElementsOpacity, 0, 1);
            darkCloudsOpacity = float.Clamp(darkCloudsOpacity, 0, 1);
        }

        private void SwitchColor(Color newColor)
        {
            if (!shouldSwitchColor)
                return;

            drawColor = Color.Lerp(drawColor, newColor, switchLerp * 0.1f);
            switchLerp += 0.01f;

            if (switchLerp >= 1)
            {
                switchLerp = 0;
                shouldSwitchColor = false;
                drawColor = newColor;
            }
        }

        private Color EmpressColor()
        {
            if (Main.dayTime)
                return Color.Gold;
            else
                return Color.DeepPink;

            //Color cyan = Color.Cyan;
            //Color yellow = Color.Yellow;
            //Color pink = Color.DeepPink;
            //float choice = Main.GlobalTimeWrappedHourly % 3;

            //Main.NewText(choice);

            //if (choice < 1) return Color.Lerp(cyan, yellow, choice);
            //if (choice < 2) return Color.Lerp(yellow, pink, choice - 1);
            //if (choice < 3) return Color.Lerp(pink, cyan, choice - 2);

            return Color.Black;
        }
        #endregion

        public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
        {
            if (maxDepth < 0 || minDepth >= 0)
                return;

            var pixel = TextureAssets.MagicPixel.Value;
            Rectangle fullScreen = new(0, 0, Main.screenWidth, Main.screenHeight);

            DrawMutantSky(false, opacity, drawColor, extraElementsOpacity, mutantLifeIntensity);

            if (darkCloudsOpacity > 0)
                DrawDarkClouds(spriteBatch, pixel, fullScreen);
        }

        #region Draw Methods

        private static WrapperShaderData<ShaderEffect.Sky.BaronSkyShader.Parameters> Shader;
        private void DrawDarkClouds(SpriteBatch spriteBatch, Texture2D pixel, Rectangle fullScreen)
        {
            Shader ??= ShaderEffect.Sky.BaronSkyShader.CreateAutoloadPass();

            Shader.Parameters.mainColor = Color.Lerp(Color.Gray, Color.Blue, 0.2f).ToVector4();
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.opacity = darkCloudsOpacity * opacity;

            spriteBatch.GraphicsDevice.Textures[1] = FargoTexture.Noise.TurbulentNoise.Asset.Value;

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, Shader.Shader, FargoSoulsUtil.VanillaTransformationMatrix);

            Shader.Apply();
            spriteBatch.Draw(pixel, fullScreen, Color.White);
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, FargoSoulsUtil.VanillaTransformationMatrix);
        }

        #region Static
        private static WrapperShaderData<ShaderEffect.Sky.MutantNewBackgroundShader.Parameters> Sky;
        private static WrapperShaderData<ShaderEffect.Sky.Aurora.Parameters> Aurora;
        private static WrapperShaderData<ShaderEffect.Sky.MutantBackgroundShader.Parameters> MutantBackground;
        public static void DrawMutantSky(bool ui, float opacity, Color? newColor = null, float extraElements = 1, float mutantIntensity = 1, Vector2 positionOffset = default)
        {
            Vector2 centerOffset = Vector2.UnitY * 50;
            Vector2 screenCenter = Main.screenPosition + Main.ScreenSize.ToVector2() * 0.5f - centerOffset;
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Rectangle fullScreen = new(0, 0, Main.screenWidth, Main.screenHeight);

            var spriteBatch = Main.spriteBatch;
            Matrix transformMatrix = ui ? Main.UIScaleMatrix : FargoSoulsUtil.VanillaTransformationMatrix;
            float yLerp = ui ? 0.7f : Utils.GetLerpValue(0, (float)Main.worldSurface * 16, screenCenter.Y, true);

            Color color = newColor is null ? MutantSky.MutantColor : (Color)newColor;

            DrawGradient();
            DrawSky();

            if (!ui) DrawTvBands();

            DrawAurora();

            DrawBackground();

            if (!ui) DrawVignette();

            #region Methods
            void DrawGradient()
            {
                spriteBatch.Draw(ModContent.Request<Texture2D>($"FargowiltasSouls/Content/Sky/MutantSky").Value, fullScreen, color * opacity * 1.2f);
            }

            void DrawSky()
            {
                var space = ModContent.Request<Texture2D>("FargowiltasSouls/Content/Sky/deepspace");

                Sky ??= ShaderEffect.Sky.MutantNewBackgroundShader.CreateAutoloadPass();

                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, Sky.Shader, transformMatrix);

                Sky.Parameters.radius = Main.screenHeight * 1.6f;
                Sky.Parameters.time = Main.GlobalTimeWrappedHourly;
                Sky.Parameters.anchorPoint = screenCenter - Vector2.UnitY * Main.screenHeight * 2;
                Sky.Parameters.screenPosition = Main.screenPosition;
                Sky.Parameters.screenSize = Main.ScreenSize.ToVector2();
                Sky.Parameters.maxOpacity = opacity * 1 * 0.5f * extraElements * 0.4f;

                spriteBatch.GraphicsDevice.Textures[1] = space.Value;

                Sky.Apply();

                spriteBatch.Draw(pixel, fullScreen, Color.White);

                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, null, transformMatrix);
            }

            void DrawAurora()
            {
                var texture = ModContent.Request<Texture2D>("FargowiltasSouls/Content/Sky/Aurora").Value;
                var mainColor = Color.Lerp(Color.White * 0.65f, Color.Blue, 0.15f).ToVector4();

                spriteBatch.GraphicsDevice.Textures[1] = FargoTexture.Noise.HarshNoise.Asset.Value;
                spriteBatch.GraphicsDevice.Textures[2] = texture;
                spriteBatch.GraphicsDevice.Textures[3] = FargoTexture.Noise.ColorNoiseMap.Asset.Value;
                spriteBatch.GraphicsDevice.SamplerStates[3] = SamplerState.LinearWrap;

                Aurora ??= ShaderEffect.Sky.Aurora.CreateAutoloadPass();

                Aurora.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
                Aurora.Parameters.opacity = opacity * extraElements * 0.7f;
                Aurora.Parameters.mainColor = mainColor;


                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.AnisotropicClamp, DepthStencilState.None, Main.Rasterizer, Aurora.Shader, transformMatrix);

                Aurora.Apply();

                spriteBatch.Draw(pixel, fullScreen, Color.White);

                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, transformMatrix);
            }

            void DrawBackground()
            {
                var bg = Background.Value;
                float[] scalers = [0.1f, 0.15f, 0.2f];
                float[] yOffset = [0f, 80f, 240f];
                float[] colorLerps = [0.2f, 0.5f, 0.9f];

                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointWrap, DepthStencilState.None, Main.Rasterizer, null, transformMatrix);

                for (int i = 0; i < 3; i++)
                {
                    Color bgColor = Color.Lerp(color, Color.Black, colorLerps[i]);
                    Rectangle bgFrame = new(0, bg.Height / 3 * i, (int)((bg.Width * 1.5f) + Main.screenWidth), bg.Height);

                    Vector2 bgPosition = new
                    (
                        -screenCenter.X * scalers[i] % bg.Width + positionOffset.X,
                        MathHelper.Lerp(Main.screenHeight / 2 + yOffset[i], Main.screenHeight * (ui ? 0.5f : 0.85f) + yOffset[i] / 2, 1 - yLerp) + positionOffset.Y
                    );

                    spriteBatch.Draw(bg, bgPosition, bgFrame, bgColor * opacity);
                }

                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, transformMatrix);
            }

            if (!ui) return;

            void DrawVignette()
            {
                spriteBatch.Draw(ModContent.Request<Texture2D>($"FargowiltasSouls/Content/Sky/MutantVignette").Value, fullScreen, (Color.Blue) * 1 * 0.15f * opacity);
            }

            void DrawTvBands()
            {
                var risingFlame = ModContent.Request<Texture2D>("FargowiltasSouls/Content/Sky/MutantFlame");

                MutantBackground ??= ShaderEffect.Sky.MutantBackgroundShader.CreateAutoloadPass();

                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, MutantBackground.Shader, transformMatrix);

                MutantBackground.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
                MutantBackground.Parameters.screenPosition = Main.screenPosition;
                MutantBackground.Parameters.screenSize = Main.ScreenSize.ToVector2();
                MutantBackground.Parameters.scrollSpeed = opacity;
                MutantBackground.Parameters.opacity = opacity * extraElements * mutantIntensity;

                MutantBackground.Apply();

                spriteBatch.GraphicsDevice.Textures[1] = risingFlame.Value;

                spriteBatch.Draw(pixel, fullScreen, default);

                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, transformMatrix);
            }
            #endregion
        }
        #endregion
        #endregion
    }

    public class MutantLightingSystem : ModSystem
    {
        public float progress;
        public bool shouldFillProgress => Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.mutantBoss, ModContent.NPCType<MutantBoss>()) && !Main.gameMenu;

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
                float backgroundLightingMult = 0.12f;
                backgroundColor.R = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.R, Color.White.R * backgroundLightingMult, progress);
                backgroundColor.G = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.G, Color.White.G * backgroundLightingMult, progress);
                backgroundColor.B = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.B, Color.White.B * backgroundLightingMult, progress);

                float tileBrightness = 150f;
                tileColor.R = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.R, tileBrightness, progress);
                tileColor.G = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.G, tileBrightness, progress);
                tileColor.B = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.B, tileBrightness, progress);
            }
        }
    }
}