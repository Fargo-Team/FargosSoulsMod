
using FargowiltasSouls.Content.Bosses.AbomBoss;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Renderers
{
    [Autoload(Side = ModSide.Client)]
    public class FlameFieldRenderer : ModSystem
    {
        public static RenderTarget2D RenderTarget;
        public int LastAbomDirection;

        public override void Load()
        {
            var gd = Main.graphics.GraphicsDevice;
            Main.QueueMainThreadAction(() =>
            {
                RenderTarget = new RenderTarget2D(gd, (int)gd.Viewport.Width, (int)gd.Viewport.Height);
            });

            Main.OnPreDraw += PrepareTarget;
            Main.OnResolutionChanged += resolution => FargoSoulsUtil.ResizeRenderTarget(ref RenderTarget, resolution);
            On_Main.DrawProjectiles += DrawProjectiles;
        }

        public override void Unload()
        {
            Main.QueueMainThreadAction(() =>
            {
                RenderTarget.Dispose();
            });
        }

        public override void OnWorldUnload() => LastAbomDirection = -1;

        public override void PostUpdateNPCs()
        {
            int whoAmI = EModeGlobalNPC.abomBoss;
            int type = ModContent.NPCType<AbomBoss>();

            var active = Main.IsNPCActiveAndOneOfTypes(whoAmI, type);
            if (!active)
                return;

            var npc = Main.npc[whoAmI];
            bool lasers = npc.ai[0] == 11 || npc.ai[0] == 13;
            if (!lasers)
                return;

            LastAbomDirection = npc.direction;
        }

        private void DrawProjectiles(On_Main.orig_DrawProjectiles orig, Main self)
        {
            orig(self);

            var projectiles = Main.projectile.Where(match => match.active && match.type == ModContent.ProjectileType<AbomDeathray>());
            if (!projectiles.Any())
                return;

            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.EffectMatrix);

            DrawTarget(Main.spriteBatch);

            Main.spriteBatch.End();
        }
        private static Core.WrapperShaderData<ShaderEffect.Projectiles.GenericDeathray.Parameters> GenericDeathray;
        private static Core.WrapperShaderData<ShaderEffect.Projectiles.FlameFieldShader.Parameters> FlameField;
        private void PrepareTarget(GameTime gameTime)
        {
            var projectiles = Main.projectile.Where(match => match.active && match.type == ModContent.ProjectileType<AbomDeathray>());
            if (!projectiles.Any())
                return;

            GenericDeathray ??= ShaderEffect.Projectiles.GenericDeathray.CreateAutoloadPass();
            PrepareGenericDeathray(GenericDeathray);

            var graphicDevice = Main.instance.GraphicsDevice;
            var oldTargets = graphicDevice.GetRenderTargets();
            var spriteBatch = Main.spriteBatch;

            graphicDevice.SetRenderTarget(RenderTarget);
            graphicDevice.Clear(Color.Transparent);

            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.EffectMatrix);
            foreach (var projectile in projectiles)
            {
                Vector2 laserStart = projectile.Center;
                Vector2 laserEnd = laserStart + projectile.velocity.SafeNormalize(Vector2.Zero) * 6000;

                List<Vector2> controlPoints = [];
                for (int i = 0; i < 12; i++)
                    controlPoints.Add(Vector2.Lerp(laserStart, laserEnd, i / (float)(12 - 1f)));

                var deathRay = (projectile?.ModProjectile as AbomDeathray);
                FargoSoulsUtil.RenderTrail(controlPoints.ToArray(), deathRay.WidthFunction, AbomDeathray.ColorFunction, projectile.Size / 2, GenericDeathray.Shader, 20, BlendState.Additive);
            }
            spriteBatch.End();

            graphicDevice.SetRenderTargets(oldTargets);
        }

        #region Helper Methods
        private void DrawTarget(SpriteBatch spriteBatch)
        {
            FlameField ??= ShaderEffect.Projectiles.FlameFieldShader.CreateAutoloadPass();
            PrepareFlameField();

            spriteBatch.Draw(RenderTarget, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), Color.White);
        }

        private void PrepareFlameField()
        {
            Color color = AbomSword.midColor;
            Vector2 screenSize = Main.ScreenSize.ToVector2();
            Vector2 parallaxOffset = Main.screenPosition / screenSize;

            var noise = ModContent.Request<Texture2D>("FargowiltasSouls/Content/Sky/MutantFlame");

            Main.graphics.GraphicsDevice.Textures[0] = RenderTarget;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.LinearClamp;
            Main.graphics.GraphicsDevice.Textures[1] = noise.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            FlameField.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            FlameField.Parameters.mainColor = color.ToVector4();
            FlameField.Parameters.side = LastAbomDirection;
            FlameField.Parameters.parallax = parallaxOffset;
            FlameField.Parameters.screenSize = screenSize;
            FlameField.Parameters.noiseSize = noise.Value.Size();
            FlameField.Apply();
        }

        private void PrepareGenericDeathray(Core.WrapperShaderData<ShaderEffect.Projectiles.GenericDeathray.Parameters> shader)
        {
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Trails.MutantStreak.Asset.Value;

            shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            shader.Parameters.mainColor = new Color(240, 220, 240, 0).ToVector3();
            shader.Parameters.stretchAmount = 4;
            shader.Parameters.scrollSpeed = 1f;
            shader.Parameters.uColorFadeScaler = 1;
            shader.Parameters.useFadeIn = false;

            shader.Apply();
        }
        #endregion
    }
}
