using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Content.Bosses.Champions.Cosmos;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Linq;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Renderers
{
    [Autoload(Side = ModSide.Client)]
    public class EridanusDeathrayRenderer : ModSystem
    {
        public static RenderTarget2D DeathrayTarget;
        public static bool ActuallyDrawing { get; private set; }
        private static WrapperShaderData<ShaderEffect.Trails.EridanusDeathray.Parameters> Shader;

        public override void Load()
        {
            Main.QueueMainThreadAction(() =>
            {
                FargoSoulsUtil.ResizeRenderTarget(ref DeathrayTarget, Main.ScreenSize.ToVector2(), false);
            });

            Main.OnPreDraw += PrepareDeathrayTarget;
            Main.OnResolutionChanged += (resolution) => FargoSoulsUtil.ResizeRenderTarget(ref DeathrayTarget, resolution);
            DrawAtLayerSystem.OnAfterProjectiles += DrawDeathrayTarget;
        }

        public override void Unload()
        {
            Main.QueueMainThreadAction(DeathrayTarget.Dispose);
        }

        public static Color ColorFunction(float progress)
        {
            Color color = Color.Lerp(Color.Cyan, Color.DodgerBlue, 0.85f);
            return color * 0.85f;
        }

        private static void PrepareShader(GraphicsDevice gd)
        {
            Shader ??= ShaderEffect.Trails.EridanusDeathray.CreateAutoloadPass();

            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            Shader.Apply();

            gd.Textures[0] = FargoTexture.Trails.CosmosStreak.Asset.Value;
            gd.SamplerStates[0] = SamplerState.PointWrap;
            gd.Textures[1] = FargoTexture.Noise.CracksNoise.Asset.Value;
            gd.SamplerStates[1] = SamplerState.LinearWrap;
        }

        private void DrawDeathrayTarget()
        {
            if (!ActuallyDrawing)
                return;

            var spriteBatch = Main.spriteBatch;
            Rectangle fullScreen = new(0, 0, Main.screenWidth, Main.screenHeight);
            Color color = Color.White;

            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.EffectMatrix);
            spriteBatch.Draw(DeathrayTarget, fullScreen, color);
            spriteBatch.End();
        }

        private void PrepareDeathrayTarget(GameTime obj)
        {
            var deathrays = Main.projectile.Where(p => p.active && (p.type == ModContent.ProjectileType<CosmosDeathray>() || p.type == ModContent.ProjectileType<CosmosDeathray2>() || p.type == ModContent.ProjectileType<CosmosDeathray3>()));
            ActuallyDrawing = deathrays.Any();

            if (!ActuallyDrawing)
                return;

            var spriteBatch = Main.spriteBatch;
            var gd = Main.instance.GraphicsDevice;
            var oldTargets = gd.GetRenderTargets();
            const int drawLength = 3000;

            gd.SetRenderTarget(DeathrayTarget);
            gd.Clear(Color.Transparent);

            PrepareShader(gd);

            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Matrix.Identity);

            foreach (var deathray in deathrays)
            {
                DrawDeathray(deathray, drawLength);
            }

            spriteBatch.End();

            gd.SetRenderTargets(oldTargets);
        }

        private void DrawDeathray(Projectile projectile, int drawLength)
        {
            float WidthFunction(float progress)
            {
                float baseWidth = 2.35f * projectile.width * projectile.scale / 2;
                float progressReal = progress * 2;

                return baseWidth * (progressReal == 1 ? 1 : 1 - float.Pow(2, -30 * progressReal));
            }

            Vector2[] drawPosition = projectile.GetLaserControlPoints(5, projectile.localAI[1] * 1.1f).ToArray();
            FargoSoulsUtil.RenderTrail(drawPosition, WidthFunction, ColorFunction, default, Shader.Shader, 5, BlendState.AlphaBlend);
        }
    }
}