using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Bosses.BanishedBaron;
using FargowiltasSouls.Content.Items.Placables.Furniture.Monoliths;
using FargowiltasSouls.Core.Globals;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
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
        public struct SkyBolt
        {
            public int TimeLeft;
            public Vector2 Scale;
            public Vector2 Position;
            public Vector2 NoiseOffset;
        }

        public int SkyBoltTimer;
        public int SkyBoltMaxTime;
        public List<SkyBolt> Bolts = [];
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

            Main.LocalPlayer.TryGetModPlayer<BaronMonolithPlayer>(out BaronMonolithPlayer b);
            bool active = Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.baronBoss, ModContent.NPCType<BanishedBaron>()) || b.baronMonolith > 0;
            if (active)
            {
                if (++SkyBoltTimer > SkyBoltMaxTime)
                {
                    SkyBoltTimer = 0;
                    SkyBoltMaxTime = Main.rand.Next(15, 45);

                    CreateSkyBolt();
                }

                intensity += increment;
                if (intensity > 1)
                    intensity = 1;
            }
            else
            {
                SkyBoltTimer = 0;
                SkyBoltMaxTime = 0;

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

                UpdateAndDrawBolts();
            }

        }
        #endregion

        #region Helper Methods
        void DrawDarkenBackground(SpriteBatch spriteBatch, float minDepth, float maxDepth)
        {
            var pixel = TextureAssets.MagicPixel.Value;
            Rectangle fullScreen = new(0, 0, Main.screenWidth, Main.screenHeight);
            Color color = Color.Black * 0.65f * intensity;

            spriteBatch.Draw(pixel, fullScreen, color);
        }

        void DrawGradient(SpriteBatch spriteBatch)
        {
            var texture = Texture.Value;
            Rectangle fullScreen = new(0, 0, Main.screenWidth, Main.screenHeight);

            spriteBatch.Draw(texture, fullScreen, SkyColor * intensity * 0.65f);
        }

        void DrawLightningClouds(SpriteBatch spriteBatch, float minDepth, float maxDepth)
        {
            var pixel = TextureAssets.MagicPixel.Value;
            Rectangle fullScreen = new(0, 0, Main.screenWidth, Main.screenHeight);

            var clouds = ShaderManager.GetShader("FargowiltasSouls.BaronSkyShader");
            clouds.SetTexture(FargoAssets.TurbulentNoise, 1);
            clouds.TrySetParameter("mainColor", (Color.Lerp(Color.DarkGray, SkyColor, 0.65f)).ToVector4());
            clouds.TrySetParameter("globalTime", Main.GlobalTimeWrappedHourly);
            clouds.TrySetParameter("screenPosition", Main.screenPosition);
            clouds.TrySetParameter("screenSize", Main.ScreenSize.ToVector2());

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Texture, BlendState.AlphaBlend, null, null, null, clouds.WrappedEffect, FargoSoulsUtil.VanillaTransformationMatrix);
            spriteBatch.Draw(pixel, fullScreen, Color.White);
            spriteBatch.ResetToDefault();
        }

        void CreateSkyBolt()
        {
            if (Main.dedServ)
                return;

            int count = Main.rand.Next(1, 3);
            for (int i = 0; i < count; i++)
            {
                var bolt = new SkyBolt()
                {
                    TimeLeft = 40,
                    Scale = new Vector2(Main.rand.NextFloat(1, 2), Main.rand.NextFloat(0.5f, 0.8f)),
                    Position = Main.rand.NextVector2FromRectangle(new(0, 0, Main.screenWidth, Main.screenHeight / 7)),
                    NoiseOffset = Main.rand.NextVector2Circular(0.5f, 0.5f)
                };

                Bolts.Add(bolt);
            }
        }

        void UpdateAndDrawBolts()
        {
            if (Main.dedServ)
                return;

            Bolts.RemoveAll(bolt => bolt.TimeLeft <= 0);

            //Texture2D boltTexture = ModContent.Request<Texture2D>("Terraria/Images/Misc/VortexSky/Bolt").Value;
            //Vector2 origin = boltTexture.Size() / 2;

            var spriteBatch = Main.spriteBatch;
            var texture = FargoAssets.BloomTexture.Value;
            Vector2 origin = texture.Size() / 2;

            for (int i = 0; i < Bolts.Count; i++)
            {
                SkyBolt updatedBolt = Bolts[i];
                updatedBolt.TimeLeft--;

                Bolts[i] = updatedBolt;

                float opacity = MathF.Sin(Bolts[i].TimeLeft * MathHelper.Pi / 50);

                var shader = ShaderManager.GetShader("FargowiltasSouls.BaronSkyBoltShader");
                shader.SetTexture(FargoAssets.TurbulentNoise, 1);
                shader.TrySetParameter("globalTime", Main.GlobalTimeWrappedHourly);
                shader.TrySetParameter("opacity", opacity);
                shader.TrySetParameter("randOffset", Bolts[i].NoiseOffset);
                shader.TrySetParameter("mainColor", Color.Violet.ToVector4());

                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Texture, BlendState.Additive, null, null, null, shader.WrappedEffect, Main.BackgroundViewMatrix.EffectMatrix);
                spriteBatch.Draw(texture, Bolts[i].Position, null, Color.White, 0, origin, Bolts[i].Scale, SpriteEffects.None, 0);
                Main.spriteBatch.ResetToDefault();
            }
        }
        #endregion
    }
}