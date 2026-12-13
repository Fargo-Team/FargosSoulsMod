using Daybreak.Common.Rendering;

using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Bosses.Champions.Life;
using FargowiltasSouls.Content.Bosses.Lifelight;
using FargowiltasSouls.Content.Items.Placables.Furniture.Monoliths;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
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

        public override void Update(GameTime gameTime)
        {
            bool npcAlive = Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.lifeLightBoss, ModContent.NPCType<Lifelight>()) || Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.championBoss, ModContent.NPCType<LifeChampion>());
            float inc = 0.01f;

            BeaconofLightPlayer p = Main.LocalPlayer.GetModPlayer<BeaconofLightPlayer>();
            bool active = npcAlive || p.beaconofLight > 0;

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

                    LifelightLeaf.Spawn(time, Main.screenPosition + position, velocity, scale);
                }

                int count = 2;
                for (int i = 0; i < count; i++)
                {
                    Spawn();
                }
            }

            void CheckFilter()
            {
                Filter filter = Filters.Scene["FargowiltasSouls:Darkness"];
                if (filter.IsActive())
                    return;

                //filter.GetShader().Shader.Parameters["globalTime"].SetValue(Main.GlobalTimeWrappedHourly);
                filter.GetShader().Shader.Parameters["opacity"].SetValue(opacity);
                //filter.GetShader().Shader.Parameters["mainColor"].SetValue(MainColor.ToVector4());

                //filter.GetShader().Shader.Parameters["strength"].SetValue(0.25f);
                //filter.GetShader().Shader.Parameters["scroll"].SetValue(new Vector2(0.1f * float.Sin(Main.GlobalTimeWrappedHourly * 0.0001f), 0));
                filter.GetShader().UseImage(FargoTexture.Noise.TurbulentNoise.Asset, 1, SamplerState.LinearWrap);

                filter.Activate(Vector2.Zero);
            }
        }

        private float GroundInterpolation()
        {
            Vector2 screenCenter = Main.screenPosition + Main.ScreenSize.ToVector2() * 0.5f;
            return Utils.GetLerpValue(0, (float)Main.worldSurface * 16, screenCenter.Y, true);
        }

        private static WrapperShaderData<ShaderEffect.Sky.LifelightSky.Parameters> Shader;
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

                Shader ??= ShaderEffect.Sky.LifelightSky.CreateAutoloadPass();
                Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
                Shader.Parameters.opacity = opacity;
                Shader.Parameters.zoom = Main.GameViewMatrix.Zoom.X;
                Shader.Parameters.mainColor = MainColor.ToVector4();

                Shader.Parameters.posOffset = GroundInterpolation() - 0.85f;
                spriteBatch.GraphicsDevice.Textures[1] = FargoTexture.Noise.TurbulentNoise.Asset.Value;

                Shader.Apply();

                using (spriteBatch.Scope())
                {
                    spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, Shader.Shader, FargoSoulsUtil.VanillaTransformationMatrix);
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

    public class LifelightSkySystem : ModSystem
    {
        public const string SkyName = "FargowiltasSouls:LifelightSky";
        public static bool IsActive => SkyManager.Instance[SkyName] != null && SkyManager.Instance[SkyName].IsActive();
        public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor)
        {
            if (Main.gameMenu)
                return;

            if (!IsActive)
                return;

            LifelightSky instance = (LifelightSky)SkyManager.Instance[SkyName];
            Color newColor = Color.Lerp(Color.DarkSlateBlue, Color.Black, 0.35f);
            float tileBrightness = 175f;

            backgroundColor = Color.Lerp(backgroundColor, newColor, instance.CurrentOpacity);
            tileColor.R = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.R, tileBrightness, instance.CurrentOpacity);
            tileColor.G = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.G, tileBrightness, instance.CurrentOpacity);
            tileColor.B = (byte)MathHelper.Lerp(Main.ColorOfTheSkies.B, tileBrightness, instance.CurrentOpacity);
        }
    }
}
