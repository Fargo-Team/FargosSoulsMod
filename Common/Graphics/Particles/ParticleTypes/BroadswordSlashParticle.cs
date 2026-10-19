using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles.Core;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Threading;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;

public class BroadswordSlashParticle : BaseParticle
{
    private static Asset<Texture2D> BroadswordSlashTexture => AssetReferences.Common.Graphics.Particles.ParticleTextures.BroadswordSlash.Asset;

    private int timeLeft;
    private int whoDoIBelongTo;
    private bool Glow;

    public Player Owner => Main.player[whoDoIBelongTo];

    public void SetTypeInfo(Player player, Color color, bool glow)
    {
        Position = player.Center;
        Velocity = Vector2.Zero;
        Scale = new(1f);
        Lifetime = player.itemAnimationMax;
        DrawColor = color;
        Glow = glow;
        whoDoIBelongTo = player.whoAmI;
        Opacity = 0f;
        timeLeft = player.HeldItem.useAnimation;
    }

    public override void FetchFromPool()
    {
        base.FetchFromPool();
        Glow = false;
        timeLeft = 10;
        whoDoIBelongTo = 0;
    }

    public override void Update(ref ParticleRendererSettings settings)
    {
        timeLeft--;
        if (timeLeft <= 2)
            ShouldBeRemovedFromRenderer = true;

        int amount = (int)(Math.Min(8f / Owner.itemAnimationMax, 0.23f) * Owner.itemAnimationMax);
        if (Owner.itemAnimation > Owner.itemAnimationMax - amount) 
            Opacity = MathHelper.Lerp(Opacity, 0.7f, 0.4f);
        else 
            Opacity = MathHelper.Lerp(Opacity, -0.5f, 0.2f);
        Opacity = MathHelper.Clamp(Opacity, 0f, 1f);

        if (Owner.itemAnimationMax <= 5)
            Opacity = 0.3f;
    }

    public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch)
    {
        float rot = Owner.itemRotation - MathHelper.ToRadians(Owner.direction == 1 ? 45 : 135) + MathHelper.ToRadians(45f);
        float itemScale = Owner.GetAdjustedItemScale(Owner.HeldItem);
        Color col = DrawColor.MultiplyRGBA(new(Opacity, Opacity, Opacity, Glow ? 0f : Opacity));
        if (!Glow)
            col = col.MultiplyRGBA(Lighting.GetColor((Owner.Center / 16).ToPoint()));

        spritebatch.Draw(
            BroadswordSlashTexture.Value, Owner.itemLocation - Main.screenPosition, BroadswordSlashTexture.Frame(), col, rot,
            new Vector2(0 + 40, 128 - 40), 1f * (TextureAssets.Item[Owner.HeldItem.type].Value.Size().Length() * itemScale / 90f), SpriteEffects.None, 0f
            );
    }
}
