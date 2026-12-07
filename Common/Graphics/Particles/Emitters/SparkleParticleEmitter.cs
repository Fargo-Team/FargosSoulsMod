using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;

namespace FargowiltasSouls.Common.Graphics.Particles.Emitters;

public static class SparkleParticleEmitter
{
    private static Asset<Texture2D> SmallSparkleTexture => AssetReferences.Common.Graphics.Particles.ParticleTextures.SmallSparkle.Asset;
    private static Asset<Texture2D> BigSparkleTexture => AssetReferences.Common.Graphics.Particles.ParticleTextures.BigSparkle.Asset;

    public static void SpawnBigSparkle(ParticleSpawnSettings settings, Func<float, float>? easingFunction = null, float rotationSpeed = 0f, bool pixelated = false, DrawLayer drawLayer = DrawLayer.AfterDusts)
    {
        FadeInOutParticle particle = GlobalParticlePools.FadeInOutParticlePool.RequestParticle();
        particle.SetBasicInfo(BigSparkleTexture);
        particle.MapSpawnSettings(settings);
        particle.ShouldDrawAdditively = settings.DrawAdditively ?? true;
        particle.ShouldAdjustToLightingColor = settings.AdjustToLightColor ?? false;

        particle.NormalizedFadeInTime = 0.02f;
        particle.NormalizedFadeOutTime = 0.86f;
        if (easingFunction != null)
            particle.FadeEasingFunction = easingFunction;

        particle.VelocityMultiplier = new Vector2(0.99f);
        particle.RotationIncrement = rotationSpeed;

        GlobalParticleSystem.AddParticleToSystem(particle, drawLayer, pixelated);
    }

    public static void SpawnBigSparkleWithBloom(ParticleSpawnSettings settings, Func<float, float>? easingFunction = null, float rotationSpeed = 0f, Color? bloomColor = null, float bloomOpacity = 1f, Vector2? bloomScale = null, bool pixelated = false, DrawLayer drawLayer = DrawLayer.AfterDusts)
    {
        FadeInOutBackglowParticle particle = GlobalParticlePools.FadeInOutBackglowParticlePool.RequestParticle();
        particle.SetBasicInfo(BigSparkleTexture);
        particle.MapSpawnSettings(settings);
        particle.ShouldDrawAdditively = settings.DrawAdditively ?? true;
        particle.ShouldAdjustToLightingColor = settings.AdjustToLightColor ?? false;

        particle.NormalizedFadeInTime = 0.02f;
        particle.NormalizedFadeOutTime = 0.86f;
        if (easingFunction != null)
            particle.FadeEasingFunction = easingFunction;

        particle.VelocityMultiplier = new Vector2(0.99f);
        particle.RotationIncrement = rotationSpeed;
        particle.BackingBloomDrawColor = bloomColor ?? Color.White;
        particle.BackingBloomOpacity = bloomOpacity;
        particle.BackingBloomScale = bloomScale ?? Vector2.One;

        GlobalParticleSystem.AddParticleToSystem(particle, drawLayer, pixelated);
    }

    public static void SpawnSmallSparkle(ParticleSpawnSettings settings, Func<float, float>? easingFunction = null, float rotationSpeed = 0f, bool pixelated = false, DrawLayer drawLayer = DrawLayer.AfterDusts)
    {
        FadeInOutParticle particle = GlobalParticlePools.FadeInOutParticlePool.RequestParticle();
        particle.SetBasicInfo(SmallSparkleTexture);
        particle.MapSpawnSettings(settings);
        particle.ShouldDrawAdditively = settings.DrawAdditively ?? true;
        particle.ShouldAdjustToLightingColor = settings.AdjustToLightColor ?? false;

        particle.NormalizedFadeInTime = 0.02f;
        particle.NormalizedFadeOutTime = 0.86f;
        if (easingFunction != null)
            particle.FadeEasingFunction = easingFunction;

        particle.VelocityMultiplier = new Vector2(0.99f);
        particle.RotationIncrement = rotationSpeed;

        GlobalParticleSystem.AddParticleToSystem(particle, drawLayer, pixelated);
    }

    public static void SpawnSmallSparkleWithBloom(ParticleSpawnSettings settings, Func<float, float>? easingFunction = null, float rotationSpeed = 0f, Color? bloomColor = null, float bloomOpacity = 0.2f, Vector2? bloomScale = null, bool pixelated = false, DrawLayer drawLayer = DrawLayer.AfterDusts)
    {
        FadeInOutBackglowParticle particle = GlobalParticlePools.FadeInOutBackglowParticlePool.RequestParticle();
        particle.SetBasicInfo(SmallSparkleTexture);
        particle.MapSpawnSettings(settings);
        particle.ShouldDrawAdditively = settings.DrawAdditively ?? true;
        particle.ShouldAdjustToLightingColor = settings.AdjustToLightColor ?? false;

        particle.NormalizedFadeInTime = 0.02f;
        particle.NormalizedFadeOutTime = 0.86f;
        if (easingFunction != null)
            particle.FadeEasingFunction = easingFunction;

        particle.VelocityMultiplier = new Vector2(0.99f);
        particle.RotationIncrement = rotationSpeed;
        particle.BackingBloomDrawColor = bloomColor ?? Color.White;
        particle.BackingBloomOpacity = bloomOpacity;
        particle.BackingBloomScale = bloomScale ?? Vector2.One * 0.2f;

        GlobalParticleSystem.AddParticleToSystem(particle, drawLayer, pixelated);
    }
}
