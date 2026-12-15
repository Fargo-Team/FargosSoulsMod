//using FargowiltasSouls.Common.Graphics.Particles;
//using Microsoft.Xna.Framework.Graphics;
//using Terraria;
//using Terraria.Graphics.Effects;
//using Terraria.ID;
//using Terraria.ModLoader;

//namespace FargowiltasSouls.Common.Graphics.Renderers
//{
//    public class ShockwaveRenderer : ModSystem
//    {
//        public static bool IsActive;
//        public static float Opacity;

//        public override void OnWorldUnload() => Reset();
//        public override void PostUpdateDusts()
//        {
//            float inc = 0.1f;
//            Opacity = float.Clamp(Opacity, 0, 1);

//            Filter filter = Filters.Scene["FargowiltasSouls:ShockwaveDistort"];
//            if (!IsActive)
//            {
//                switch (Opacity)
//                {
//                    case > 0: Opacity -= inc; break;
//                    case <= 0:
//                        if (filter.IsActive())
//                        {
//                            filter.Deactivate();
//                        }
//                        break;
//                }
//                return;
//            }

//            Opacity += inc;
//            SetFilter();
//            IsActive = false;
//        }

//        private void Reset()
//        {
//            IsActive = false;
//            Opacity = 0;
//        }

//        public void SetFilter()
//        {
//            if (Main.netMode == NetmodeID.Server)
//                return;

//            Filter filter = Filters.Scene["FargowiltasSouls:ShockwaveDistort"];

//            filter.GetShader().Shader.Parameters["zoom"].SetValue(Main.GameViewMatrix.Zoom);
//            filter.GetShader().Shader.Parameters["globalTime"].SetValue(Main.GlobalTimeWrappedHourly);
//            filter.GetShader().Shader.Parameters["strength"].SetValue(1f);

//            //filter.GetShader().UseImage(FargoTexture.Noise.TurbulentNoise.Asset, 1, SamplerState.LinearWrap);
//            filter.GetShader().UseImage(ShockwaveParticleRenderer.RenderTarget, 1);

//            Filters.Scene.Activate("FargowiltasSouls:ShockwaveDistort");
//        }
//    }
//}
