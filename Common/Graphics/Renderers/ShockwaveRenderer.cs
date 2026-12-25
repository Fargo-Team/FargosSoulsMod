using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Renderers
{
    [Autoload(Side = ModSide.Client)]
    public class ShockwaveRenderer : ModSystem
    {
        #region Shockwave
        public struct Shockwave(Vector2 position, int time, float scale, float opacityMul = 1)
        {
            public Vector2 Position = position;
            public int Timer;
            public int LifeTime = time;

            public float Opacity;
            public float OpacityMul = opacityMul;
            public float Scale;
            public float MaxScale = scale;

            public void Update()
            {
                float ratio = Timer / (float)LifeTime;
                Timer++;
                Scale = MaxScale * ratio;

                float progress = float.Sin(Timer * float.Pi / (float)LifeTime);
                Opacity = (1 - float.Pow(1 - progress, 5)) * OpacityMul;
            }
        }

        private static List<Shockwave> activeShockwaves = [];
        public static RenderTarget2D ShockwaveTarget;

        public static int MaxShockwaves => 300;
        public static bool CanSpawn => Lighting.NotRetro && Lighting.Mode != Terraria.Graphics.Light.LightMode.White;

        public static void Spawn(Shockwave shockwave)
        {
            if (activeShockwaves.Count > MaxShockwaves)
                return;

            activeShockwaves.Add(shockwave);
        }

        private void UpdateShockwaves()
        {
            if (activeShockwaves.Count == 0)
            {
                IsActive = false;
                return;
            }

            IsActive = true;
            activeShockwaves.RemoveAll(match => match.Timer > match.LifeTime);
            for (int i = 0; i < activeShockwaves.Count; i++)
            {
                var updated = activeShockwaves[i];
                updated.Update();
                activeShockwaves[i] = updated;
            }
        }

        private void PrepareRenderTarget(Microsoft.Xna.Framework.GameTime obj)
        {
            if (activeShockwaves.Count == 0 || !CanSpawn)
                return;

            var spriteBatch = Main.spriteBatch;
            var graphicDevice = Main.instance.GraphicsDevice;
            var oldTargets = graphicDevice.GetRenderTargets();

            graphicDevice.SetRenderTarget(ShockwaveTarget);
            graphicDevice.Clear(Color.Transparent);

            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            DrawShockwaves(spriteBatch);
            spriteBatch.End();

            graphicDevice.SetRenderTargets(oldTargets);
        }

        private void DrawShockwaves(SpriteBatch spriteBatch)
        {
            var texture = FargoTexture.AdditiveTextures.Shockwave.Asset.Value;
            Vector2 origin = texture.Size() / 2;

            foreach (var shockwave in activeShockwaves)
            {
                spriteBatch.Draw(texture, shockwave.Position - Main.screenPosition, null, Color.White * shockwave.Opacity, 0, origin, shockwave.Scale, SpriteEffects.None, 0);
            }
        }
        #endregion

        public override void Load()
        {
            var gd = Main.graphics.GraphicsDevice;
            Main.QueueMainThreadAction(() =>
            {
                FargoSoulsUtil.ResizeRenderTarget(ref ShockwaveTarget, Main.ScreenSize.ToVector2(), false);
            });

            Main.OnPreDraw += PrepareRenderTarget;
            Main.OnResolutionChanged += resolution => FargoSoulsUtil.ResizeRenderTarget(ref ShockwaveTarget, resolution);
            On_Main.DrawDust += DrawRetroShockwaves;
        }

        public override void Unload()
        {
            var gd = Main.graphics.GraphicsDevice;
            Main.QueueMainThreadAction(() =>
            {
                ShockwaveTarget.Dispose();
            });

            Main.OnPreDraw -= PrepareRenderTarget;
        }

        public static bool IsActive;
        public static float Opacity;

        public override void OnWorldUnload() => Reset();
        public override void PostUpdateDusts()
        {
            UpdateShockwaves();

            if (!CanSpawn)
                return;

            float inc = 0.1f;
            Opacity = float.Clamp(Opacity, 0, 1);

            Filter filter = Filters.Scene["FargowiltasSouls:ShockwaveDistort"];
            if (!IsActive)
            {
                if (filter.IsActive())
                {
                    filter.Opacity = 0;
                    filter.Deactivate();
                }
                return;
            }

            Opacity += inc;
            SetFilter();

            IsActive = false;
        }

        private void DrawRetroShockwaves(On_Main.orig_DrawDust orig, Main self)
        {
            orig(self);

            if (activeShockwaves.Count == 0 || CanSpawn)
                return;

            var spriteBatch = Main.spriteBatch;
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            DrawShockwaves(spriteBatch);
            spriteBatch.End();
        }

        #region Helper methods
        private void Reset()
        {
            IsActive = false;
            Opacity = 0;
        }

        public void SetFilter()
        {
            if (Main.netMode == NetmodeID.Server)
                return;

            Filter filter = Filters.Scene["FargowiltasSouls:ShockwaveDistort"];

            filter.GetShader().Shader.Parameters["strength"].SetValue(5f);
            filter.GetShader().UseImage(ShockwaveTarget, 1, SamplerState.LinearClamp);

            if (!filter.IsActive())
            {
                Filters.Scene.Activate("FargowiltasSouls:ShockwaveDistort");
            }
        }
        #endregion
    }
}