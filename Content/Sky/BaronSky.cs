using Daybreak.Common.Rendering;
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
using Terraria.GameContent.RGB;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Sky
{
    public class BaronSky : CustomSky
    {
        #region Sky bolts
        public struct SkyBolt(int time, Vector2 position, Vector2 scale, Vector2 offset)
        {
            public int TimeLeft = time;
            public int MaxTime = time;
            public Vector2 Position = position;
            public Vector2 Scale = scale;
            public Vector2 Offset = offset;
            public float Opacity;

            public void Update()
            {
                TimeLeft--;
                Opacity = MathF.Sin(TimeLeft / (float)MaxTime);
            }
        }

        public int SkyBoltTimer;
        public int SkyBoltMaxTime;
        public const int SkyBoltMax = 200;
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
            if (Main.dedServ)
                return;

            Texture = ModContent.Request<Texture2D>($"FargowiltasSouls/Content/Sky/BaronSky");
        }

        public override float GetCloudAlpha() => MathHelper.Lerp(1, 0, intensity);
        public override Color OnTileColor(Color inColor) => Color.Lerp(inColor, SkyColor, intensity - 0.25f);
        private static Core.WrapperShaderData<Core.AssetReferences.Assets.Effects.Shaders.BaronSkyBoltShader.Parameters> BoltShader;
        private static Core.WrapperShaderData<Core.AssetReferences.Assets.Effects.Shaders.BaronSkyShader.Parameters> SkyShader;
        public override void Update(GameTime gameTime)
        {
            const float increment = 0.01f;

            Main.LocalPlayer.TryGetModPlayer<BaronMonolithPlayer>(out BaronMonolithPlayer b);
            bool active = Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.baronBoss, ModContent.NPCType<BanishedBaron>()) || b.baronMonolith > 0;
            if (active)
            {
                intensity += increment;
                if (intensity > 1)
                    intensity = 1;

                if (++SkyBoltTimer > SkyBoltMaxTime)
                {
                    SkyBoltTimer = 0;
                    SkyBoltMaxTime = Main.rand.Next(10, 20);

                    CreateSkyBolt();
                }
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

            UpdateBolts();
        }

        #region Draw
        public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
        {
            if (maxDepth >= 0 && minDepth < 0)
            {
                DrawDarkenBackground(spriteBatch, minDepth, maxDepth);
            }

            if (minDepth >= 10 && maxDepth <= float.MaxValue)
            {
                DrawGradient(spriteBatch);
            }

            if (minDepth >= 0 && maxDepth <= float.MaxValue)
            {
                DrawGradient(spriteBatch); // don't remove that. it just works, okay?

                DrawLightningClouds(spriteBatch, minDepth, maxDepth);
                DrawBolts();
            }
        }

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

            spriteBatch.Draw(texture, fullScreen, SkyColor * intensity * 0.5f);
        }

        void DrawLightningClouds(SpriteBatch spriteBatch, float minDepth, float maxDepth)
        {
            var pixel = TextureAssets.MagicPixel.Value;
            Rectangle fullScreen = new(0, 0, Main.screenWidth, Main.screenHeight);

            SkyShader ??= Core.AssetReferences.Assets.Effects.Shaders.BaronSkyShader.CreateAutoloadPass();

            SkyShader.Parameters.mainColor = (Color.Lerp(Color.DarkGray, SkyColor, 0.65f)).ToVector4();
            SkyShader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            SkyShader.Parameters.opacity = intensity;

            spriteBatch.GraphicsDevice.Textures[1] = FargoAssets.TurbulentNoise.Value;

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, SkyShader.Shader, FargoSoulsUtil.VanillaTransformationMatrix);

            SkyShader.Apply();

            spriteBatch.Draw(pixel, fullScreen, Color.White);
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, FargoSoulsUtil.VanillaTransformationMatrix);
        }
        #endregion

        #region Helper Methods
        void CreateSkyBolt()
        {
            if (Main.dedServ || Bolts.Count > 200)
                return;

            int count = Main.rand.Next(0, 4);
            Vector2 spawnPos = Main.LocalPlayer.Center;
            Vector2 screenPos = Main.ScreenSize.ToVector2();

            for (int i = 0; i < count; i++)
            {
                Vector2 position = new(Main.rand.Next(Main.screenWidth), Main.rand.Next(100));

                var bolt = new SkyBolt(20, position, new Vector2(2f, 0.5f), Main.rand.NextVector2Circular(10, 10));
                Bolts.Add(bolt);
            }
        }

        void UpdateBolts()
        {
            if (Main.dedServ)
                return;

            Bolts.RemoveAll(bolt => bolt.TimeLeft <= 0);

            for (int i = 0; i < Bolts.Count; i++)
            {
                SkyBolt updatedBolt = Bolts[i];
                updatedBolt.Update();
                Bolts[i] = updatedBolt;
            }
        }

        void DrawBolts()
        {
            if (Main.dedServ)
                return;

            var spriteBatch = Main.spriteBatch;
            var texture = FargoAssets.BloomTexture.Value;
            Vector2 origin = texture.Size() / 2;

            BoltShader ??= Core.AssetReferences.Assets.Effects.Shaders.BaronSkyBoltShader.CreateAutoloadPass();

            BoltShader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            BoltShader.Parameters.mainColor = Color.Violet.ToVector4() * intensity;

            spriteBatch.GraphicsDevice.Textures[1] = FargoAssets.CrustyNoise.Value;

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, BoltShader.Shader, FargoSoulsUtil.VanillaTransformationMatrix);

            foreach (var bolt in Bolts)
            {
                BoltShader.Parameters.opacity = bolt.Opacity;
                BoltShader.Parameters.offset = bolt.Offset;

                BoltShader.Apply();

                spriteBatch.Draw(texture, bolt.Position, null, Color.White, 0, origin, bolt.Scale, SpriteEffects.None, 0);
            }

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, FargoSoulsUtil.VanillaTransformationMatrix);
        }
        #endregion
    }
}