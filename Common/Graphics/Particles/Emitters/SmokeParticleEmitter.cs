using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using System;
using Terraria;

namespace FargowiltasSouls.Common.Graphics.Particles.Emitters;

public static class SmokeParticleEmitter
{
    /// <summary>
    /// Can spawn either <see cref="SmokeParticle"/> or <see cref="BlendingSmokeParticle"/> depending on the value of the <i><c>blendsWithEachother</c></i> parameter. <br/>
    /// If true, the latter particle will be spawned and instances will visually appear to blend with other nearby instances seamlessly.
    /// </summary>
    public static void SpawnSmoke(ParticleSpawnSettings settings, bool blendsWithEachother = false, float scaleChangeRate = 0.2f, float? rotationOffset = null, bool fadeToGray = false, bool pixelated = false, DrawLayer drawLayer = DrawLayer.AfterDusts)
    {
        var particle = GlobalParticlePools.SmokeParticlePool.RequestParticle();
        if (blendsWithEachother)
            particle = GlobalParticlePools.BlendingSmokeParticlePool.RequestParticle();

        particle.MapSpawnSettings(settings);
        particle.ScaleChangeRate = scaleChangeRate;
        particle.RotationOffset = rotationOffset ?? Main.rand.NextFloat(MathF.Tau);
        particle.FadeToGray = fadeToGray;
        particle.FrameY = Main.rand.Next(8);

        GlobalParticleSystem.AddParticleToSystem(particle, drawLayer, pixelated);
    }

    /// <summary>
    /// Can spawn either <see cref="SmokeParticle"/> or <see cref="BlendingSmokeParticle"/> depending on the value of the <i><c>blendsWithEachother</c></i> parameter. <br/>
    /// If true, the latter particle will be spawned and instances will visually appear to blend with other nearby instances seamlessly.
    /// </summary>
    public static void SpawnSmoke(ParticleSpawnSettings settings, bool blendsWithEachother = false, float scaleChangeRate = 0.2f, float? rotationOffset = null, bool fadeToGray = false, bool pixelated = false, DrawLayer drawLayer = DrawLayer.AfterDusts, params Color[] lifetimeColorPalette)
    {
        var particle = GlobalParticlePools.SmokeParticlePool.RequestParticle();
        if (blendsWithEachother)
            particle = GlobalParticlePools.BlendingSmokeParticlePool.RequestParticle();

        particle.MapSpawnSettings(settings);
        particle.SetTypeInfo([..lifetimeColorPalette]);
        particle.ScaleChangeRate = scaleChangeRate;
        particle.RotationOffset = rotationOffset ?? Main.rand.NextFloat(MathF.Tau);
        particle.FadeToGray = fadeToGray;
        particle.FrameY = Main.rand.Next(8);

        GlobalParticleSystem.AddParticleToSystem(particle, drawLayer, pixelated);
    }
}
