using FargowiltasSouls.Content.Bosses.DeviBoss;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Renderers
{
    public class SceneDarknessRenderer : ModSystem
    {
        #region Spotlights
        public struct SpotLight(Vector2 position, Vector2 scale)
        {
            public Vector2 Position = position;
            public Vector2 Scale = scale;
        }

        internal static RenderTarget2D DarknessTarget;
        private static Asset<Texture2D> LightTexture;
        private static List<SpotLight> ActiveSpotlights = [];

        #endregion

        public static bool IsActive
        {
            get
            {
                if (Main.gameMenu || EModeGlobalNPC.deviBoss == -1)
                    return false;

                if (!Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.deviBoss, ModContent.NPCType<DeviBoss>()))
                    return false;
                NPC devi = Main.npc[EModeGlobalNPC.deviBoss];
                return devi.ai[0] > -2; // not dead state
            }
        }

        public static float Opacity;

        public override void Load()
        {
            if (!Main.dedServ)
            {
                LightTexture = ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/AdditiveTextures/Spotlight");

                var gd = Main.graphics.GraphicsDevice;
                Main.QueueMainThreadAction(() =>
                {
                    DarknessTarget = new RenderTarget2D(gd, (int)gd.Viewport.Width, (int)gd.Viewport.Height);
                    Main.OnPreDraw += PrepareRenderTarget;
                });

            }
        }

        public override void Unload()
        {   
            if (!Main.dedServ)
            {
                Main.QueueMainThreadAction(() =>
                {
                    DarknessTarget.Dispose();
                    Main.OnPreDraw -= PrepareRenderTarget;
                });
            }
        }

        public override void OnWorldUnload()
        {
            
        }

        #region Render Target
        private void PrepareRenderTarget(GameTime gametime)
        {
            /*if (!IsActive)
                return;

            var graphicDevice = Main.instance.GraphicsDevice;
            var spriteBatch = Main.spriteBatch;

            graphicDevice.SetRenderTarget(DarknessTarget);
            graphicDevice.Clear(Color.Transparent);*/

        }

        #endregion

        public override void PostUpdateEverything()
        {
            if (!IsActive)
                return;

            float inc = 0.01f;
            Opacity = float.Clamp(Opacity, 0, 1);

            var devi = FargoSoulsUtil.NPCExists(EModeGlobalNPC.deviBoss, ModContent.NPCType<DeviBoss>());
            if (devi == null)
                return;
            bool border = devi.ai[0] == 14 || devi.ai[0] == 13 || devi.ai[0] == 12;

            Filter filter = Filters.Scene["FargowiltasSouls:Darkness"];

            if (!border)
            {
                if (Opacity > 0)
                    Opacity -= inc / 3;

                if (Opacity <= 0)
                    filter.Deactivate();

                return;
            }

            Opacity += inc;

            filter.GetShader().Shader.Parameters["opacity"].SetValue(Opacity);
            filter.GetShader().UseImage(DarknessTarget, 1);
            filter.Activate(Vector2.Zero);
        }
    }
}
