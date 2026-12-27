using Microsoft.Xna.Framework.Graphics;

namespace FargowiltasSouls.Common.Graphics;

public static class CustomBlendStates
{
    /// <summary>
    /// Creates a pixel that retains the highest components from the foreground and background pixels.
    /// </summary>
    public static readonly BlendState LightenOnly = new BlendState
    {
        ColorBlendFunction = BlendFunction.Max,
        ColorSourceBlend = Blend.One,
        ColorDestinationBlend = Blend.One,
        AlphaBlendFunction = BlendFunction.Max,
        AlphaSourceBlend = Blend.One,
        AlphaDestinationBlend = Blend.One
    };

    /// <summary>
    /// The opposite of <see cref="BlendState.Additive"/>. Subtracts pixel values of one layer with the other.
    /// </summary>
    public static readonly BlendState Subtractive = new BlendState
    {
        ColorBlendFunction = BlendFunction.ReverseSubtract,
        ColorSourceBlend = Blend.SourceAlpha,
        ColorDestinationBlend = Blend.One,
        AlphaBlendFunction = BlendFunction.ReverseSubtract,
        AlphaSourceBlend = Blend.SourceAlpha,
        AlphaDestinationBlend = Blend.One
    };
}
