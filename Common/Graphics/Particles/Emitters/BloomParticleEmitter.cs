using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;

namespace FargowiltasSouls.Common.Graphics.Particles.Emitters;

public static class BloomParticleEmitter
{
    private static Asset<Texture2D> BloomCircleTexture => AssetReferences.Common.Graphics.Particles.ParticleTextures.Bloom.Asset;
    private static Asset<Texture2D> LightBallTexture => AssetReferences.Common.Graphics.Particles.ParticleTextures.Light.Asset;

    public static void SpawnScalingBloom(ParticleSpawnSettings settings, float scaleUpRatio = 0.1f, float scaleDownRatio = 0.9f, Vector2? minScale = null, Vector2? maxScale = null, Func<float, float>? easingFunction = null, bool pixelated = false, DrawLayer drawLayer = DrawLayer.AfterDusts)
    {
        ScaleUpDownParticle particle = GlobalParticlePools.ScaleUpDownParticlePool.RequestParticle();
        particle.SetBasicInfo(baseTexture: BloomCircleTexture);
        particle.MapSpawnSettings(settings);
        particle.ShouldDrawAdditively = settings.DrawAdditively ?? true;
        particle.ShouldAdjustToLightingColor = settings.AdjustToLightColor ?? false;

        particle.NormalizedScaleUpTime = scaleUpRatio;
        particle.NormalizedScaleDownTime = scaleDownRatio;
        if (easingFunction != null)
            particle.ScaleEasingFunction = easingFunction;
        particle.MinScale = minScale ?? Vector2.Zero;
        particle.MaxScale = maxScale ?? Vector2.One;

        GlobalParticleSystem.AddParticleToSystem(particle, drawLayer, pixelated);
    }

    public static void SpawnFadingBloom(ParticleSpawnSettings settings, float fadeInRatio = 0.1f, float fadeOutRatio = 0.9f, float? maxOpacity = null, Func<float, float>? easingFunction = null, bool pixelated = false, DrawLayer drawLayer = DrawLayer.AfterDusts)
    {
        FadeInOutParticle particle = GlobalParticlePools.FadeInOutParticlePool.RequestParticle();
        particle.SetBasicInfo(BloomCircleTexture);
        particle.MapSpawnSettings(settings);
        particle.ShouldDrawAdditively = settings.DrawAdditively ?? true;
        particle.ShouldAdjustToLightingColor = settings.AdjustToLightColor ?? false;

        particle.NormalizedFadeInTime = fadeInRatio;
        particle.NormalizedFadeOutTime = fadeOutRatio;
        if (easingFunction != null)
            particle.FadeEasingFunction = easingFunction;
        particle.MaxOpacity = maxOpacity;

        GlobalParticleSystem.AddParticleToSystem(particle, drawLayer, pixelated);
    }

    public static void SpawnScalingGlowBall(ParticleSpawnSettings settings, float scaleUpRatio = 0.1f, float scaleDownRatio = 0.9f, Vector2? minScale = null, Vector2? maxScale = null, Func<float, float>? easingFunction = null, Color? bloomColor = null, float bloomOpacity = 0.2f, Vector2? bloomScale = null, bool pixelated = false, DrawLayer drawLayer = DrawLayer.AfterDusts)
    {
        ScaleUpDownBackglowParticle particle = GlobalParticlePools.ScaleUpDownBackglowParticlePool.RequestParticle();
        particle.SetBasicInfo(LightBallTexture);
        particle.MapSpawnSettings(settings);
        particle.ShouldDrawAdditively = settings.DrawAdditively ?? true;
        particle.ShouldAdjustToLightingColor = settings.AdjustToLightColor ?? false;

        particle.NormalizedScaleUpTime = scaleUpRatio;
        particle.NormalizedScaleDownTime = scaleDownRatio;
        if (easingFunction != null)
            particle.ScaleEasingFunction = easingFunction;
        particle.MinScale = minScale ?? Vector2.Zero;
        particle.MaxScale = maxScale ?? Vector2.One;
        particle.BackingBloomDrawColor = bloomColor ?? Color.White;
        particle.BackingBloomOpacity = bloomOpacity;
        particle.BackingBloomScale = bloomScale ?? Vector2.One * 0.2f;

        GlobalParticleSystem.AddParticleToSystem(particle, drawLayer, pixelated);
    }

    public static void SpawnFadingGlowBall(ParticleSpawnSettings settings, float fadeInRatio = 0.1f, float fadeOutRatio = 0.9f, float? maxOpacity = null, Color? bloomColor = null, float bloomOpacity = 0.2f, Vector2? bloomScale = null, Func<float, float>? easingFunction = null, bool pixelated = false, DrawLayer drawLayer = DrawLayer.AfterDusts)
    {
        FadeInOutBackglowParticle particle = GlobalParticlePools.FadeInOutBackglowParticlePool.RequestParticle();
        particle.SetBasicInfo(LightBallTexture);
        particle.MapSpawnSettings(settings);
        particle.ShouldDrawAdditively = settings.DrawAdditively ?? true;
        particle.ShouldAdjustToLightingColor = settings.AdjustToLightColor ?? false;

        particle.NormalizedFadeInTime = fadeInRatio;
        particle.NormalizedFadeOutTime = fadeOutRatio;
        if (easingFunction != null)
            particle.FadeEasingFunction = easingFunction;
        particle.MaxOpacity = maxOpacity;
        particle.BackingBloomDrawColor = bloomColor ?? Color.White;
        particle.BackingBloomOpacity = bloomOpacity;
        particle.BackingBloomScale = bloomScale ?? Vector2.One * 0.2f;

        GlobalParticleSystem.AddParticleToSystem(particle, drawLayer, pixelated);
    }
}
