using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Core;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Renderers
{
    public class BossScreamRenderer : ModSystem
    {
        public float Intensity;
        public const float MaxIntensity = 1;

        public override void PostUpdateDusts()
        {
            float inc = 0.01f;
            Intensity = Math.Clamp(Intensity, 0, 1);

            var instance = ModContent.GetInstance<ScreamParticleRenderer>();
            if (instance == null || instance.Count == 0)
            {
                if (Intensity > 0)
                    Intensity -= inc;
                return;
            }

            Intensity += inc;

            if (!ClientConfig.Instance.PhotosensitivityMode)
                SetFilter();
        }

        private void SetFilter()
        {
            float filterPower = 1f;
            float offset = 1;

            var filter = ShaderManager.GetFilter("FargowiltasSouls.Scream");
            filter.SetTexture(FargoAssets.DottedNoise, 1);
            filter.SetTexture(ScreamParticleRenderer.RenderTarget, 2);
            filter.TrySetParameter("globalTime", Main.GlobalTimeWrappedHourly);
            filter.TrySetParameter("opacity", Intensity);

            filter.TrySetParameter("noisePower", filterPower * 0.01f);
            filter.TrySetParameter("noiseScroll", -new Vector2(0.5f, 1.5f));
            filter.TrySetParameter("chromaticOffset", offset);
            filter.Activate();
        }
    }
}
