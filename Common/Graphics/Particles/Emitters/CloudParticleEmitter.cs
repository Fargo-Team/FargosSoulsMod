using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace FargowiltasSouls.Common.Graphics.Particles.Emitters;

public static class CloudParticleEmitter
{
    private static Asset<Texture2D> CloudParticleTexture => AssetReferences.Common.Graphics.Particles.ParticleTextures.CloudParticle.Asset;

    public static void SpawnCloud(ParticleSpawnSettings settings, float growRate, bool pixelated = false, DrawLayer drawLayer = DrawLayer.AfterDusts)
    {
        FadeInOutParticle particle = GlobalParticlePools.FadeInOutParticlePool.RequestParticle();
        particle.SetBasicInfo(CloudParticleTexture, 1, 5);
        particle.MapSpawnSettings(settings);

        particle.NormalizedFadeInTime = 0f;
        particle.NormalizedFadeOutTime = 0f;
        particle.VelocityMultiplier = new(0.96f);
        particle.OpacityMultiplier = 0.4f;
        particle.ScaleIncrement = Vector2.One * 0.025f * growRate;
        particle.FrameStepY = 5;

        GlobalParticleSystem.AddParticleToSystem(particle, drawLayer, pixelated);
    }
}
