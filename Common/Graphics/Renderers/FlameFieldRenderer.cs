using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Bosses.AbomBoss;
using FargowiltasSouls.Core.Globals;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Renderers
{
    public class FlameFieldRenderer : ModSystem
    {
        public static ManagedRenderTarget RenderTarget;
        public int LastAbomDirection;

        public override void Load()
        {
            if (!Main.dedServ)
            {
                Main.QueueMainThreadAction(() =>
                {
                    RenderTarget = new(true, ManagedRenderTarget.CreateScreenSizedTarget);
                    RenderTargetManager.RenderTargetUpdateLoopEvent += PrepareTarget;
                });
            }

            On_Main.DrawProjectiles += DrawProjectiles;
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

        private void PrepareTarget()
        {
            var projectiles = Main.projectile.Where(match => match.active && match.type == ModContent.ProjectileType<AbomDeathray>());
            if (!projectiles.Any())
                return;

            ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.GenericDeathray");
            PrepareGenericDeathray(shader);

            var graphicDevice = Main.instance.GraphicsDevice;
            var spriteBatch = Main.spriteBatch;

            graphicDevice.SetRenderTarget(RenderTarget);
            graphicDevice.Clear(Color.Transparent);

            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.EffectMatrix);
            foreach (var projectile in projectiles)
            {
                List<Vector2> laserPositions = projectile.GetLaserControlPoints(12, 6000);

                var deathRay = projectile.As<AbomDeathray>();
                PrimitiveSettings laserSettings = new(deathRay.WidthFunction, AbomDeathray.ColorFunction, _ => projectile.Size * 0.5f, Shader: shader);
                PrimitiveRenderer.RenderTrail(laserPositions, laserSettings, 60);
            }
            spriteBatch.End();
        }

        #region Helper Methods
        private void DrawTarget(SpriteBatch spriteBatch)
        {
            ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.FlameFieldShader");
            PrepareFlameField(shader);

            spriteBatch.Draw(RenderTarget, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), Color.White);
        }

        private void PrepareFlameField(ManagedShader shader)
        {
            Color color = AbomSword.midColor;
            Vector2 screenSize = Main.ScreenSize.ToVector2();
            Vector2 parallaxOffset = Main.screenPosition / screenSize;

            var noise = ModContent.Request<Texture2D>("FargowiltasSouls/Content/Sky/MutantFlame");

            shader.SetTexture(RenderTarget, 0);
            shader.SetTexture(noise, 1);

            shader.TrySetParameter("globalTime", Main.GlobalTimeWrappedHourly);
            shader.TrySetParameter("mainColor", color);
            shader.TrySetParameter("side", LastAbomDirection);
            shader.TrySetParameter("parallax", parallaxOffset);
            shader.TrySetParameter("screenSize", screenSize);
            shader.TrySetParameter("noiseSize", noise.Value.Size());
            shader.Apply();
        }

        private void PrepareGenericDeathray(ManagedShader shader)
        {
            shader.SetTexture(FargoAssets.FadedThinGlowStreak.Value, 1);
            shader.TrySetParameter("mainColor", new Color(240, 220, 240, 0));
            shader.TrySetParameter("stretchAmount", 4);
            shader.TrySetParameter("scrollSpeed", 1f);
            shader.TrySetParameter("uColorFadeScaler", 1f);
            shader.TrySetParameter("useFadeIn", false);
        }
        #endregion
    }
}
