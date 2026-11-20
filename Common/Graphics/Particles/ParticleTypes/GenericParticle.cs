using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;

public class GenericParticle : BaseParticle
{
    public Vector2? VelocityIncrement;
    public Vector2? ScaleIncrement;
    public float? OpacityIncrement;
    public float? RotationIncrement;
    public float? VelocityRotationIncrement;

    public Vector2? VelocityMultiplier;
    public Vector2? ScaleMultiplier;
    public float? OpacityMultiplier;
    public float? RotationMultiplier;

    public float? MaxOpacity;
    public float? MaxVelocityX;
    public float? MaxVelocityY;

    public bool RotateTowardsVelocity;
    public float? RotationOffset;

    public int FrameStepX;
    public int FrameStepY;

    private int frameCounterX = 0;
    private int frameCounterY = 0;

    public override void FetchFromPool()
    {
        base.FetchFromPool();
        VelocityIncrement = null;
        ScaleIncrement = null;
        OpacityIncrement = null;
        RotationIncrement = null;
        VelocityRotationIncrement = null;

        VelocityMultiplier = null;
        ScaleMultiplier = null;
        OpacityMultiplier = null;
        RotationMultiplier = null;

        MaxOpacity = null;
        MaxVelocityX = null;
        MaxVelocityY = null;

        RotateTowardsVelocity = false;
        RotationOffset = null;
    }

    public override void Update(ref ParticleRendererSettings settings)
    {
        base.Update(ref settings);
        float rotationOffset = RotationOffset ?? 0f;

        // Incrementers.
        if (VelocityIncrement.HasValue)
            Velocity += VelocityIncrement.Value;
        if (ScaleIncrement.HasValue)
            Scale += ScaleIncrement.Value;
        if (OpacityIncrement.HasValue)
            Opacity += OpacityIncrement.Value;
        if (RotationIncrement.HasValue)
            Rotation += RotationIncrement.Value + rotationOffset;
        if (VelocityRotationIncrement.HasValue)
            Velocity = Velocity.RotatedBy(VelocityRotationIncrement.Value);

        // Multipliers.
        if (VelocityMultiplier.HasValue)
            Velocity *= VelocityMultiplier.Value;
        if (ScaleMultiplier.HasValue)
            Scale *= ScaleMultiplier.Value;
        if (OpacityMultiplier.HasValue)
            Opacity *= OpacityMultiplier.Value;
        if (RotationMultiplier.HasValue)
            Rotation *= RotationMultiplier.Value + rotationOffset;

        if (RotateTowardsVelocity)
            Rotation = Velocity.ToRotation() + rotationOffset;

        // Clamps.
        float maxOpacity = MaxOpacity ?? 1f;
        Opacity = MathHelper.Clamp(Opacity, 0f, maxOpacity);

        // Animation.
        if (FrameStepX > 0)
        {
            if (frameCounterX >= FrameStepX)
            {
                FrameX++;
                FrameX %= MaxHorizontalFrames;
                frameCounterX = 0;
            }        
            frameCounterX++;
        }

        if (FrameStepY > 0)
        {
            if (frameCounterY >= FrameStepY)
            {
                FrameY++;
                FrameY %= MaxVerticalFrames;
                frameCounterY = 0;
            }
            frameCounterY++;
        }

        if (MaxVelocityX.HasValue)
            Velocity.X = MathHelper.Clamp(Velocity.X, -MaxVelocityX.Value, MaxVelocityX.Value);
        if (MaxVelocityY.HasValue)
            Velocity.Y = MathHelper.Clamp(Velocity.Y, -MaxVelocityY.Value, MaxVelocityY.Value);
    }

    public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch)
    {
        Vector2 drawPosition = Position + settings.AnchorPosition;
        Rectangle drawRec = BaseTexture.Value.Frame(MaxHorizontalFrames, MaxVerticalFrames, FrameX, FrameY);
        Color lightColor = ShouldAdjustToLightingColor ? AdjustDrawColorToLightingColor(DrawColor) : DrawColor;
        Color drawColor = ShouldDrawAdditively ? AdjustColorToAlphaZero(lightColor) : lightColor;
        spriteBatch.Draw(BaseTexture.Value, drawPosition, drawRec, drawColor * Opacity, Rotation, drawRec.Size() * 0.5f, Scale, 0, 0f);
    }
}

public class GenericBackglowParticle : GenericParticle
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