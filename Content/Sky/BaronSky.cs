using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Bosses.BanishedBaron;
using FargowiltasSouls.Core.Globals;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Sky
{
    public class BaronSky : CustomSky
    {
        #region Lightnings
        public class BaronSkyBolt
        {
            public int Timeleft;
            public float Scale;
            public Vector2 Position;
        }

        public int LightningTimer;
        public int LightningTimerMax;
        public List<BaronSkyBolt> Lights = [];
        #endregion

        #region Variables
        public static bool isActive;
        public static float intensity;

        public static Color SkyColor = new(84, 119, 120);
        public static Color GetSkyColor(Color inColor) => Color.Lerp(inColor, SkyColor, intensity);

        private static Asset<Texture2D> Texture;
        #endregion

        #region Abstract Overridables
        public override bool IsActive() => isActive;
        public override void Activate(Vector2 position, params object[] args) => isActive = true;
        public override void Deactivate(params object[] args) => isActive = false;
        public override void Reset() => isActive = false;
        #endregion

        public override void OnLoad()
        {
            Texture = ModContent.Request<Texture2D>($"FargowiltasSouls/Content/Sky/BaronSky");
        }

        public override Color OnTileColor(Color inColor) => Color.Lerp(inColor, SkyColor, intensity - 0.25f);

        public override void Update(GameTime gameTime)
        {
            const float increment = 0.01f;
            const int lightTime = 120;

            if (FargoSoulsUtil.BossIsAlive(ref EModeGlobalNPC.baronBoss, ModContent.NPCType<BanishedBaron>()))
            {
                LightningTimer++;
                if (LightningTimer > lightTime)
                {
                    LightningTimer = 0;
                    LightningTimerMax = Main.rand.Next(60, 300);

                    CreateLightning();
                }

                intensity += increment;
                if (intensity > 1)
                    intensity = 1;
            }
            else
            {
                LightningTimer = 0;
                LightningTimerMax = 0;

                intensity -= increment;
                if (intensity < 0)
                {
                    intensity = 0;
                    Deactivate();
                }
            }

            if (SkyManager.Instance["Ambience"].IsActive()) // FUCK YOOOOUUUUUU
                SkyManager.Instance.Deactivate("Ambience");
        }

        #region Draw
        public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
        {
            Color color = GetSkyColor(Color.Transparent) * 0.35f;

            DrawGradient(spriteBatch);
            if (maxDepth >= 0 && minDepth < 0)
            {
                DrawDarkenBackground(spriteBatch, minDepth, maxDepth);
                DrawLightningClouds(spriteBatch, minDepth, maxDepth);
            }

            RunLightningLogic();
        }
        #endregion

        #region Helper Methods
        void DrawDarkenBackground(SpriteBatch spriteBatch, float minDepth, float maxDepth)
        {
            var pixel = TextureAssets.MagicPixel.Value;
            Rectangle fullScreen = new(0, 0, Main.screenWidth, Main.screenHeight);
            Color color = Color.Black * 0.45f * intensity;

            spriteBatch.Draw(pixel, fullScreen, color);
        }

        void DrawGradient(SpriteBatch spriteBatch)
        {
            var texture = Texture.Value;
            Rectangle fullScreen = new(0, 0, Main.screenWidth, Main.screenHeight);

            spriteBatch.Draw(texture, fullScreen, SkyColor * intensity * 0.35f);
        }

        void DrawLightningClouds(SpriteBatch spriteBatch, float minDepth, float maxDepth)
        {
            var pixel = TextureAssets.MagicPixel.Value;
            Rectangle fullScreen = new(0, 0, Main.screenWidth, Main.screenHeight);

            var clouds = ShaderManager.GetShader("FargowiltasSouls.BaronSkyShader");
            clouds.SetTexture(FargoAssets.TurbulentNoise, 1);
            clouds.TrySetParameter("mainColor", (Color.Lerp(Color.DarkGray, SkyColor, 0.65f)).ToVector4());
            clouds.TrySetParameter("globalTime", Main.GlobalTimeWrappedHourly);

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Texture, BlendState.AlphaBlend, null, null, null, clouds.WrappedEffect, Main.BackgroundViewMatrix.EffectMatrix);
            spriteBatch.Draw(pixel, fullScreen, Color.White);
            spriteBatch.ResetToDefault();
        }

        void CreateLightning()
        {
            if (Main.dedServ)
                return;

            int count = Main.rand.Next(1, 5);
            for (int i = 0; i < count; i++)
            {
                var light = new BaronSkyBolt()
                {
                    Timeleft = 90,
                    Scale = Main.rand.NextFloat(0.1f, 1f),
                    Position = Main.rand.NextVector2FromRectangle(new(0, 0, Main.screenWidth, Main.screenHeight / 4))
                };

                Lights.Add(light);
            }

            Main.NewText(count);
        }

        // TODO: better lightning logic.
        void RunLightningLogic()
        {
            if (Main.dedServ)
                return;

            Lights.RemoveAll(bolt => bolt.Timeleft <= 0);

            Texture2D boltTexture = ModContent.Request<Texture2D>("Terraria/Images/Misc/VortexSky/Bolt").Value;
            Vector2 origin = boltTexture.Size() / 2;

            for (int i = 0; i < Lights.Count; i++)
            {
                var light = Lights[i];

                light.Timeleft--;

                float opacity = (float)light.Timeleft / 30;
                Main.spriteBatch.Draw(boltTexture, light.Position, null, Color.HotPink * opacity, 0, origin, light.Scale, SpriteEffects.None, 0);
            }
        }
        #endregion
    }
}