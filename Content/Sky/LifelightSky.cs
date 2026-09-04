using Daybreak.Common.Rendering;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Bosses.Lifelight;
using FargowiltasSouls.Core.Globals;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Sky
{
    public class LifelightSky : CustomSky
    {
        private bool isActive;
        private float opacity;
        private Asset<Texture2D> SkyTexture;

        public Color MainColor => new(255, 114, 215);

        public float CurrentOpacity => opacity;

        #region Abstract Overridables
        public override bool IsActive() => isActive;
        public override void Activate(Vector2 position, params object[] args) => isActive = true;
        public override void Deactivate(params object[] args) => isActive = false;
        public override void Reset() => isActive = false;
        #endregion

        public override void OnLoad()
        {
            SkyTexture = ModContent.Request<Texture2D>("FargowiltasSouls/Content/Sky/LifelightSky");
        }

        public override Color OnTileColor(Color inColor) => Color.Lerp(inColor, MainColor, opacity - 0.65f);

        public override void Update(Microsoft.Xna.Framework.GameTime gameTime)
        {
            bool active = Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.lifeLightBoss, ModContent.NPCType<Lifelight>());
            float inc = 0.01f;

            if (active)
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

            opacity = float.Clamp(opacity, 0, 1);
        }

        private void ActiveUpdate()
        {
            CheckFilter();
            SpawnLeafs();

            void SpawnLeafs()
            {
                if (!Main.rand.NextBool(4) || Main.gamePaused || !Main.hasFocus)
                    return;

                void Spawn()
                {
                    int time = 240;
                    float scale = 1;
                    Vector2 position = Vector2.UnitX * Main.rand.NextFloat(-Main.screenWidth * 1.2f, Main.screenWidth * 1.2f);
                    Vector2 velocity = Vector2.UnitY * 6;

                    new LifelightLeaf(time, Main.screenPosition + position, velocity, scale).Spawn();
                }

                int count = 2;
                for (int i = 0; i < count; i++)
                {
                    Spawn();
                }
            }

            void CheckFilter()
            {
                var filter = ShaderManager.GetFilter("FargowiltasSouls.LifelightColor");
                if (filter.IsActive)
                    return;

                filter.TrySetParameter("globalTime", Main.GlobalTimeWrappedHourly);
                filter.TrySetParameter("opacity", opacity);
                filter.TrySetParameter("mainColor", MainColor.ToVector4());

                filter.TrySetParameter("strength", 0.25f);
                filter.TrySetParameter("scroll", new Vector2(0.1f * float.Sin(Main.GlobalTimeWrappedHourly * 0.0001f), 0));
                filter.SetTexture(FargoAssets.TurbulentNoise, 1);
                filter.Activate();
            }
        }

        private float GroundInterpolation()
        {
            Vector2 screenCenter = Main.screenPosition + Main.ScreenSize.ToVector2() * 0.5f;
            return Utils.GetLerpValue(0, (float)Main.worldSurface * 16, screenCenter.Y, true);
        }

        public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
        {
            if (minDepth < 3f && maxDepth <= float.MaxValue)
                DrawSmoke();

            if (minDepth >= 6f && maxDepth <= float.MaxValue)
                DrawGradient();

            void DrawSmoke()
            {
                var pixel = TextureAssets.MagicPixel.Value;
                Rectangle fullscreen = new(0, 0, Main.screenWidth, Main.screenHeight);

                var shader = ShaderManager.GetShader("FargowiltasSouls.LifelightSky");
                shader.TrySetParameter("globalTime", Main.GlobalTimeWrappedHourly);
                shader.TrySetParameter("opacity", opacity);
                shader.TrySetParameter("zoom", Main.GameViewMatrix.Zoom);
                shader.TrySetParameter("mainColor", MainColor.ToVector4());

                //shader.TrySetParameter("windSpeed", Math.Min(Main.windSpeedTarget, Main.windSpeedTarget - Main.windSpeedCurrent * 0.85f));
                shader.TrySetParameter("posOffset", GroundInterpolation() - 0.85f);
                shader.SetTexture(FargoAssets.TurbulentNoise, 1);

                using (spriteBatch.Scope())
                {
                    spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, shader.WrappedEffect, FargoSoulsUtil.VanillaTransformationMatrix);
                    spriteBatch.Draw(pixel, fullscreen, Color.White);
                    spriteBatch.End();
                }
            }

            void DrawGradient()
            {
                var texture = SkyTexture.Value;
                Rectangle fullscreen = new(0, 0, Main.screenWidth, Main.screenHeight);

                spriteBatch.Draw(texture, fullscreen, Color.Lerp(Color.Yellow, Color.OrangeRed, 0.5f) with { A = 0 } * opacity);
            }
        }
    }

    internal class LifelightSkySystem : ModSystem
    {
        public const string SkyName = "FargowiltasSouls:LifelightSky";
        public static bool IsActive => SkyManager.Instance[SkyName].IsActive();
        public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor)
        {
            if (Main.gameMenu)
                return;

            if (!IsActive)
                return;

            LifelightSky instance = (LifelightSky)SkyManager.Instance[SkyName];
            Color newColor = Color.Lerp(Color.DarkSlateBlue, Color.Black, 0.35f);

            backgroundColor = Color.Lerp(backgroundColor, newColor, instance.CurrentOpacity);
        }
    }
}
