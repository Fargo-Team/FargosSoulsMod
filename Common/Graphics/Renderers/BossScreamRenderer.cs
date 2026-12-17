
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Core;
using System;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Renderers
{
    public class BossScreamRenderer : ModSystem
    {
        public float Intensity;
        public const float MaxIntensity = 1;
        public static bool Active = false;

        public override void PostUpdateDusts()
        {
            float inc = 0.01f;
            Intensity = Math.Clamp(Intensity, 0, 1);

            //var instance = ModContent.GetInstance<ScreamParticleRenderer>();
            //Main.NewText();
            if (!Active)
            {
                if (Intensity > 0)
                    Intensity -= inc;
                return;
            }

            Intensity += inc;

            if (!ClientConfig.Instance.PhotosensitivityMode)
                SetFilter();
            Active = false;
        }

        private void SetFilter()
        {
            float filterPower = 1f;
            float offset = 1;

            Filter filter = Filters.Scene["FargowiltasSouls:Scream"];
            filter.GetShader().UseImage(FargoTexture.Noise.DottedNoise.Asset, 1);
            filter.GetShader().UseImage(ScreamParticleRenderer.RenderTarget, 2);
            filter.GetShader().Shader.Parameters["globalTime"].SetValue(Main.GlobalTimeWrappedHourly);
            filter.GetShader().Shader.Parameters["opacity"].SetValue(Intensity);


            filter.GetShader().Shader.Parameters["noisePower"].SetValue(filterPower * 0.01f);
            filter.GetShader().Shader.Parameters["noiseScroll"].SetValue(-new Vector2(0.5f, 1.5f));
            filter.GetShader().Shader.Parameters["chromaticOffset"].SetValue(offset);
            filter.Activate(Vector2.Zero);
        }
    }
}
