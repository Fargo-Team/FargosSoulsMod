using FargowiltasSouls.Assets.Textures;
using Luminance.Assets;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class BossRoarParticle : Particle
    {
        public override string AtlasTextureName => "FargowiltasSouls.ScorchParticle";
        public override BlendState BlendState => base.BlendState;
        public static int FadeTime => 15;

        public float Intensity;
        public Vector2 Scroll;
        public float BurstScale;
        public float BurstMul;
        public float BurstMaxScale;

        public BossRoarParticle(Vector2 position, int lifetime, float opacity, float intensity, Vector2 scroll, float burstMul, float burstMaxScale)
        {
            Position = position;
            Lifetime = lifetime;
            Intensity = intensity;
            Scroll = scroll;
            BurstMul = burstMul;
            BurstMaxScale = burstMaxScale;
            Opacity = opacity;
        }

        public override void Update()
        {
            var filter = ShaderManager.GetFilter("FargowiltasSouls.BossRoar");

            if (Lifetime <= 1 && filter.IsActive)
            {
                filter.Deactivate();
                return;
            }

            if (!filter.IsActive)
            {
                Vector2 screenCenter = Main.LocalPlayer.Center;
                Vector2 spawnPos = new Vector2(Main.spawnTileX, Main.spawnTileY) * 16;

                filter.SetTexture(FargoAssets.WavyNoise.Value, 1);

                filter.TrySetParameter("scroll", Scroll);
                filter.TrySetParameter("lifeTimeMax", Lifetime);
                filter.TrySetParameter("intensity", Intensity);

                filter.TrySetParameter("globalTime", Main.GlobalTimeWrappedHourly);
                filter.TrySetParameter("screenSize", Main.GameViewMatrix.Zoom);
                filter.TrySetParameter("screenPosition", Main.screenPosition);
                filter.TrySetParameter("anchorPoint", Position);
                filter.Activate();
            }

            filter.TrySetParameter("lifeTime", Time);

            float inc = 0.2f;
            BurstScale += inc * BurstMul;
            if (BurstScale > BurstMaxScale) BurstScale = 0;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            var burst = MiscTexturesRegistry.ChromaticBurst.Value;
            Vector2 origin = burst.Size() / 2;
            float opacity = Opacity * MathF.Sin(BurstScale * MathHelper.Pi / BurstMaxScale);

            spriteBatch.Draw(burst, Position - Main.screenPosition, null, Color.White with { A = 0 } * opacity, 0, origin, BurstScale, SpriteEffects.None, 0);
        }
    }
}
