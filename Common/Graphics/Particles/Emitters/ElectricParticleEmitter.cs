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

public static class ElectricParticleEmitter
{
    public static Asset<Texture2D> LightningBoltParticleTexture => AssetReferences.Common.Graphics.Particles.ParticleTextures.LightningBoltParticle.Asset;
    public static void SpawnFadingLightningBolt(ParticleSpawnSettings settings, bool pixelated = false, float fadeInRatio = 0.1f, float fadeOutRatio = 0.9f, Func<float, float>? easingFunction = null, Color? bloomColor = null, float bloomOpacity = 0.2f, Vector2? bloomScale = null, DrawLayer drawLayer = DrawLayer.AfterDusts)
    {
        FadeInOutBackglowParticle particle = GlobalParticlePools.FadeInOutBackglowParticlePool.RequestParticle();
    
        particle.SetBasicInfo(baseTexture:LightningBoltParticleTexture, maxFramesX:1, maxFramesY:4);
        particle.MapSpawnSettings(settings);
        particle.ShouldDrawAdditively = settings.DrawAdditively ?? true;
        particle.ShouldAdjustToLightingColor = settings.AdjustToLightColor ?? false;
        particle.FrameStepY = 4;
        particle.FrameY = Main.rand.Next(4);

        particle.NormalizedFadeInTime = fadeInRatio;
        particle.NormalizedFadeOutTime = fadeOutRatio;
        if (easingFunction != null)
            particle.FadeEasingFunction = easingFunction;
        particle.BackingBloomDrawColor = bloomColor ?? Color.White;
        particle.BackingBloomOpacity = bloomOpacity;
        particle.BackingBloomScale = bloomScale ?? Vector2.One * 0.2f;

        GlobalParticleSystem.AddParticleToSystem(particle, drawLayer, pixelated);
    }
}
