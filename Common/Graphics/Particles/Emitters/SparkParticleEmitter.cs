using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;

namespace FargowiltasSouls.Common.Graphics.Particles.Emitters;

public static class SparkParticleEmitter
{
    public static Asset<Texture2D> SparkParticleTexture => AssetReferences.Common.Graphics.Particles.ParticleTextures.SparkParticle.Asset;

    public static void SpawnSpark(ParticleSpawnSettings settings, Func<float, float>? easingFunction = null, bool pixelated = false, DrawLayer drawLayer = DrawLayer.AfterDusts)
    {
        FadeInOutParticle particle = GlobalParticlePools.FadeInOutParticlePool.RequestParticle();
        particle.SetBasicInfo(SparkParticleTexture);
        particle.MapSpawnSettings(settings);
        particle.ShouldDrawAdditively = settings.DrawAdditively ?? true;
        particle.ShouldAdjustToLightingColor = settings.AdjustToLightColor ?? false;

        particle.NormalizedFadeInTime = 0.01f;
        particle.NormalizedFadeOutTime = 0.02f;
        if (easingFunction != null)
            particle.FadeEasingFunction = easingFunction;

        particle.VelocityMultiplier = new Vector2(0.95f);
        particle.ScaleMultiplier = new Vector2(0.95f);
        particle.RotateTowardsVelocity = true;
        particle.RotationOffset = MathHelper.PiOver2;
        particle.Rotation = particle.Velocity.ToRotation() + particle.RotationOffset.Value;

        GlobalParticleSystem.AddParticleToSystem(particle, drawLayer, pixelated);
    }

    public static void SpawnSparkWithBloom(ParticleSpawnSettings settings, Color? bloomColor = null, float bloomOpacity = 0.2f, Vector2? bloomScale = null, Func<float, float>? easingFunction = null, bool pixelated = false, DrawLayer drawLayer = DrawLayer.AfterDusts)
    {
        FadeInOutBackglowParticle particle = GlobalParticlePools.FadeInOutBackglowParticlePool.RequestParticle();
        particle.SetBasicInfo(SparkParticleTexture);
        particle.MapSpawnSettings(settings);
        particle.ShouldDrawAdditively = settings.DrawAdditively ?? true;
        particle.ShouldAdjustToLightingColor = settings.AdjustToLightColor ?? false;

        particle.NormalizedFadeInTime = 0.01f;
        particle.NormalizedFadeOutTime = 0.02f;
        if (easingFunction != null)
            particle.FadeEasingFunction = easingFunction;

        particle.VelocityMultiplier = new Vector2(0.95f);
        particle.ScaleMultiplier = new Vector2(0.95f);
        particle.BackingBloomDrawColor = bloomColor ?? Color.White;
        particle.BackingBloomOpacity = bloomOpacity;
        particle.BackingBloomScale = bloomScale ?? Vector2.One * 0.2f;
        particle.RotateTowardsVelocity = true;
        particle.RotationOffset = MathHelper.PiOver2;
        particle.Rotation = particle.Velocity.ToRotation() + particle.RotationOffset.Value;

        GlobalParticleSystem.AddParticleToSystem(particle, drawLayer, pixelated);
    }

    public static void SpawnGravitySpark(ParticleSpawnSettings settings, float gravity, Func<float, float>? easingFunction = null, bool pixelated = false, DrawLayer drawLayer = DrawLayer.AfterDusts)
    {
        FadeInOutParticle particle = GlobalParticlePools.FadeInOutParticlePool.RequestParticle();
        
        particle.SetBasicInfo(SparkParticleTexture);
        particle.MapSpawnSettings(settings);
        particle.ShouldDrawAdditively = settings.DrawAdditively ?? true;
        particle.ShouldAdjustToLightingColor = settings.AdjustToLightColor ?? false;

        particle.NormalizedFadeInTime = 0.1f;
        particle.NormalizedFadeOutTime = 0.5f;
        if (easingFunction != null)
            particle.FadeEasingFunction = easingFunction;

        particle.VelocityMultiplier = new Vector2(0.95f);
        particle.ScaleMultiplier = new Vector2(0.95f);
        particle.RotateTowardsVelocity = true;
        particle.RotationOffset = MathHelper.PiOver2;
        particle.Rotation = particle.Velocity.ToRotation() + particle.RotationOffset.Value;
        particle.VelocityIncrement = new(0, gravity);

        GlobalParticleSystem.AddParticleToSystem(particle, drawLayer, pixelated);
    }
}
