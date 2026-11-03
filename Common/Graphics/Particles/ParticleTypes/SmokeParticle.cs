using Daybreak.Common.Rendering;
using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;

public class SmokeParticle : BaseParticle
{
    private static Asset<Texture2D> SmokeParticleTexture => AssetReferences.Common.Graphics.Particles.ParticleTextures.SmokeParticle.Asset;

    public float ScaleChangeRate;
    public float RotationOffset;
    public bool FadeToGray;
    private Color[] LifetimeColors;

    public void SetTypeInfo(params Color[] lifetimeColorPalette)
    {
        LifetimeColors = lifetimeColorPalette;
    }

    public override void FetchFromPool()
    {
        base.FetchFromPool();
        ScaleChangeRate = 0f;
        RotationOffset = 0f;
        FadeToGray = false;
        LifetimeColors = [];
    }

    public override void Update(ref ParticleRendererSettings settings)
    {
        base.Update(ref settings);

        Velocity *= 0.89f;
        Scale += Vector2.One * LifetimeCompletionRatio * ScaleChangeRate;
        Rotation = Velocity.ToRotation() + RotationOffset;

        int area = (int)(Scale.X * 50f);
        if (Collision.SolidCollision(Position - Vector2.One * area * 0.5f, area, area) && LifetimeCompletionRatio >= 0.6f)
        {
            Time += 9;
            Velocity *= 0.75f;
        }

        if (FadeToGray)
            DrawColor = Color.Lerp(DrawColor, Color.White, 0.025f);

        if (LifetimeColors != null && LifetimeColors.Length > 0)
        {
            float increment = LifetimeCompletionRatio % 0.999f;
            int currentColorIndex = (int)(increment * LifetimeColors.Length);
            Color currentColor = LifetimeColors[currentColorIndex];
            Color nextColor = LifetimeColors[(currentColorIndex + 1) % LifetimeColors.Length];
            DrawColor = Color.Lerp(currentColor, nextColor, increment * LifetimeColors.Length % 1f);
        }
    }

    public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch)
    {
        Vector2 drawPosition = Position + settings.AnchorPosition;
        float opacity = Utils.GetLerpValue(0, 0.02f, LifetimeCompletionRatio, true) * Utils.GetLerpValue(1f, 0.4f, LifetimeCompletionRatio, true) * 0.75f;
        int horizontalFrame = (int)MathF.Round(MathHelper.Lerp(0f, 2f, LifetimeCompletionRatio));
        int width = 28;
        int height = 28;
        Rectangle frame = new(width * horizontalFrame, height * FrameY, width, height);

        Color lightColor = ShouldAdjustToLightingColor ? AdjustDrawColorToLightingColor(DrawColor) : DrawColor;
        Color drawColor = ShouldDrawAdditively ? AdjustColorToAlphaZero(lightColor) : lightColor;
        spritebatch.Draw(SmokeParticleTexture.Value, drawPosition, frame, drawColor * opacity * Opacity, Rotation, frame.Size() * 0.5f, Scale, 0, 0f);
    }
}

// Doesn't need a body because there are no differences to behavior or drawing.
// The ManualParticleHandler class will handle the blending part.
public class BlendingSmokeParticle : SmokeParticle;

public class BlendingSmokeParticleHandler : ManualParticleHandler<BlendingSmokeParticle>
{
    private static Dictionary<DrawLayer, RenderTargetLease> leaseCollection = [];

    public override void DrawParticles(SpriteBatch spriteBatch, DrawLayer layer, ref ParticleRendererSettings settings)
    {
        using (spriteBatch.Scope())
        {
            if (leaseCollection.TryGetValue(layer, out var lease))
            {
                using (lease.Scope(clearColor: Color.Transparent))
                {
                    spriteBatch.Begin(SpriteSortMode.Deferred, CustomBlendStates.LightenOnly, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone, null, Matrix.CreateScale(0.5f, 0.5f, 1f));
                    base.DrawParticles(spriteBatch, layer, ref settings);
                    spriteBatch.End();
                }

                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.Transform);
                spriteBatch.Draw(lease.Target, Vector2.Zero, null, Color.White, 0f, Vector2.Zero, 2f, 0, 0f);
                spriteBatch.End();
            }
            else
            {
                Main.QueueMainThreadAction(() => { leaseCollection[layer] = ScreenspaceTargetPool.Shared.Rent(Main.graphics.GraphicsDevice, (w, h) => (w / 2, h / 2)); });
            }
        }
    }
}