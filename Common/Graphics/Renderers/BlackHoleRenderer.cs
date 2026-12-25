using FargowiltasSouls.Content.Bosses.Champions.Cosmos;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Renderers
{
    [Autoload(Side = ModSide.Client)]
    public class BlackHoleRenderer : ModSystem
    {
        #region Hole
        public struct Hole(Vector2 position, Vector2 scale)
        {
            public Vector2 Position = position;
            public Vector2 Scale = scale;

            public Hole Add()
            {
                blackHoles.Add(this);
                return this;
            }
        }

        private static List<Hole> blackHoles = [];
        public static void NewBlackHole(Hole hole) => blackHoles.Add(hole);
        private static void ClearBlackHoles() => blackHoles.Clear();

        private void PrepareBlackHoleTarget(GameTime obj)
        {
            if (!IsActive)
                return;

            var graphicDevice = Main.instance.GraphicsDevice;
            var oldTargets = graphicDevice.GetRenderTargets();
            var spriteBatch = Main.spriteBatch;

            graphicDevice.SetRenderTarget(BlackHoleTarget);
            graphicDevice.Clear(Color.Transparent);

            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            DrawToTarget(spriteBatch);

            spriteBatch.End();

            graphicDevice.SetRenderTargets(oldTargets);
        }

        private static void DrawToTarget(SpriteBatch spriteBatch)
        {
            var texture = FargoTexture.AdditiveTextures.Bloom.Asset.Value;
            Vector2 origin = texture.Size() / 2;
            var color = Color.White;

            foreach (var blackHole in blackHoles)
            {
                spriteBatch.Draw(texture, blackHole.Position - Main.screenPosition, null, color, 0, origin, blackHole.Scale, SpriteEffects.None, 0);
            }
        }
        #endregion

        public static bool IsActive => Lighting.UsingNewLighting && blackHoles.Count > 0;

        public static RenderTarget2D BlackHoleTarget;
        public static RenderTarget2D OverHoleTarget;
        public static float Opacity;

        public override void Load()
        {
            var gd = Main.graphics.GraphicsDevice;
            Main.QueueMainThreadAction(() =>
            {
                FargoSoulsUtil.ResizeRenderTarget(ref BlackHoleTarget, Main.ScreenSize.ToVector2(), false);
                FargoSoulsUtil.ResizeRenderTarget(ref OverHoleTarget, Main.ScreenSize.ToVector2(), false);
            });

            Main.OnPreDraw += PrepareBlackHoleTarget;
            Main.OnPreDraw += PrepareOverHoleTarget;
            Main.OnResolutionChanged += (resolution) =>
            {
                FargoSoulsUtil.ResizeRenderTarget(ref BlackHoleTarget, resolution);
                FargoSoulsUtil.ResizeRenderTarget(ref OverHoleTarget, resolution);
            };
        }

        public override void Unload()
        {
            Main.QueueMainThreadAction(() =>
            {
                BlackHoleTarget.Dispose();
                OverHoleTarget.Dispose();
            });
        }

        public override void OnWorldUnload() => ClearBlackHoles();
        public override void PreUpdateEntities()
        {
            if (!IsActive)
                return;

            ClearBlackHoles();
        }

        public override void PostUpdateEverything()
        {
            ActivateFilter();
        }

        private void ActivateFilter()
        {
            const string name = "FargowiltasSouls:BlackHoleDistortion";
            var filter = Filters.Scene[name];

            if (!IsActive)
            {
                if (filter.IsActive())
                {
                    filter.Opacity = 0;
                    filter.Deactivate();
                }
                return;
            }

            var shader = filter.GetShader();
            shader.UseImage(BlackHoleTarget, 1, SamplerState.LinearWrap);
            shader.UseImage(OverHoleTarget, 2, SamplerState.LinearWrap);
            shader.Shader.Parameters["opacity"].SetValue(filter.Opacity);

            if (!filter.IsActive())
            {
                Filters.Scene.Activate(name);
            }
        }

        private void PrepareOverHoleTarget(GameTime obj)
        {
            if (!IsActive)
                return;

            var graphicDevice = Main.instance.GraphicsDevice;
            var oldTargets = graphicDevice.GetRenderTargets();
            var spriteBatch = Main.spriteBatch;

            graphicDevice.SetRenderTarget(OverHoleTarget);
            graphicDevice.Clear(Color.Transparent);

            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Opaque, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            DrawNPCToTarget();
            spriteBatch.End();

            graphicDevice.SetRenderTargets(oldTargets);
        }

        private void DrawNPCToTarget()
        {
            var spriteBatch = Main.spriteBatch;
            foreach (var npc in Main.ActiveNPCs)
            {
                if (npc.type != ModContent.NPCType<CosmosChampion>())
                    continue;
                Point coords = npc.Center.ToTileCoordinates();
                Color drawColor = Lighting.GetColorClamped(coords.X, coords.Y, Color.White);
                (npc.ModNPC as CosmosChampion)?.PreDraw(spriteBatch, Main.screenPosition, drawColor);
            }
        }
    }
}