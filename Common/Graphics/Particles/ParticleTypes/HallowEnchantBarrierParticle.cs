using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;

public class HallowEnchantBarrierParticle : BaseParticle
{
    private static Asset<Texture2D> HallowEnchantBarrierTexture => AssetReferences.Common.Graphics.Particles.ParticleTextures.HallowEnchantBarrier.Asset;

    private int playerIndex;
    private Player Player
    {
        get
        {
            if (!Main.player.IndexInRange(playerIndex))
                return null;
            return Main.player[playerIndex];
        }
    }

    public void SetTypeInfo(Player player)
    {
        playerIndex = player.whoAmI;
    }

    public override void Update(ref ParticleRendererSettings settings)
    {
        if (Player is null || !Player.Alive() || Time >= Lifetime)
        {
            ShouldBeRemovedFromRenderer = true;
            return;
        }

        Position = Player.Center;
        Velocity = Vector2.Zero;
        Opacity *= Utils.GetLerpValue(1f, 0.92f, LifetimeCompletionRatio, true);
        Time++;

        if ((int)(LifetimeCompletionRatio * Lifetime) % 8 == 0)
        {
            FrameY++;
            FrameY %= MaxVerticalFrames;
        }
    }

    public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch)
    {
        if (Player is null || !Player.Alive() || Time >= Lifetime)
            return;

        Vector2 drawPosition = Player.Center + settings.AnchorPosition;
        Rectangle drawRec = HallowEnchantBarrierTexture.Value.Frame(MaxHorizontalFrames, MaxVerticalFrames, FrameX, FrameY);
        Color lightColor = ShouldAdjustToLightingColor ? AdjustDrawColorToLightingColor(DrawColor) : DrawColor;
        Color drawColor = ShouldDrawAdditively ? AdjustColorToAlphaZero(lightColor) : lightColor;
        spriteBatch.Draw(HallowEnchantBarrierTexture.Value, drawPosition, drawRec, drawColor * Opacity, Rotation, drawRec.Size() * 0.5f, Scale, 0, 0f);
    }
}
