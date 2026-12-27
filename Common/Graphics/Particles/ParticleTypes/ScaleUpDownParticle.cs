using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;

public class ScaleUpDownParticle : GenericParticle
{
    public float NormalizedScaleUpTime;
    public float NormalizedScaleDownTime;
    public Vector2 MinScale;
    public Vector2 MaxScale;
    public Func<float, float> ScaleEasingFunction = Easing.Linear;

    public override void FetchFromPool()
    {
        base.FetchFromPool();
        NormalizedScaleUpTime = 0f;
        NormalizedScaleDownTime = 1f;
        MinScale = Vector2.Zero;
        MaxScale = Vector2.One;
        ScaleEasingFunction = Easing.Linear;
    }

    public override void Update(ref ParticleRendererSettings settings)
    {
        base.Update(ref settings);

        float interpolant = Utils.GetLerpValue(0f, NormalizedScaleUpTime, LifetimeCompletionRatio, true) * Utils.GetLerpValue(1f, NormalizedScaleDownTime, LifetimeCompletionRatio, true);
        Scale = Vector2.Lerp(MinScale, MaxScale, ScaleEasingFunction(interpolant));
    }
}


public class ScaleUpDownBackglowParticle : ScaleUpDownParticle
{
    private static Asset<Texture2D> BloomCircleTexture => AssetReferences.Common.Graphics.Particles.ParticleTextures.Bloom.Asset;

    public Color BackingBloomDrawColor;
    public float BackingBloomOpacity;
    public Vector2 BackingBloomScale;

    public override void FetchFromPool()
    {
        base.FetchFromPool();
        BackingBloomDrawColor = Color.White;
        BackingBloomOpacity = 1f;
        BackingBloomScale = Vector2.One;
    }

    public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch)
    {
        Vector2 drawPosition = Position + settings.AnchorPosition;
        Color lightColor = ShouldAdjustToLightingColor ? AdjustDrawColorToLightingColor(BackingBloomDrawColor) : BackingBloomDrawColor;
        Color drawColor = ShouldDrawAdditively ? AdjustColorToAlphaZero(lightColor) : lightColor;
        spritebatch.Draw(BloomCircleTexture.Value, drawPosition, BloomCircleTexture.Value.Bounds, drawColor * BackingBloomOpacity * Opacity, Rotation, BloomCircleTexture.Size() * 0.5f, Scale * BackingBloomScale, 0, 0f);

        base.Draw(ref settings, spritebatch);
    }
}
