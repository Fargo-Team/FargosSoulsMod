using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Renderers;
using Terraria.ID;

namespace FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;

public class EvilGibParticle : BaseParticle
{
    private Asset<Texture2D> Texture = TextureAssets.Item[ItemID.RottenChunk];
    public override void FetchFromPool()
    {
        base.FetchFromPool();
        
    }
    public void SetTypeInfo(bool Crimson, Vector2 pos, Vector2 vel)
    {
        Position = pos;
        Velocity = vel;
        Lifetime = 50;
        Time = 0;
        Opacity = 1;
        Rotation = MathHelper.ToRadians(Main.rand.NextFloat(0, 180));
        if (Crimson)
        {
            //int gore = Main.rand.Next([-1, 224, 225, 226, 352, 355]);
            //if (gore.IsWithinBounds(TextureAssets.Gore.Length)) Main.instance.LoadGore(gore);
            //Texture = gore >= 0 ? TextureAssets.Gore[gore] : TextureAssets.Item[ItemID.Vertebrae];
            Texture = TextureAssets.Item[ItemID.Vertebrae];

        }
        else
        {
            //int gore = Main.rand.Next([-1, 20, 19, 110, 108, 115]);
            //if (gore.IsWithinBounds(TextureAssets.Gore.Length)) Main.instance.LoadGore(gore);
            //Texture = gore >= 0 ? TextureAssets.Gore[gore] : TextureAssets.Item[ItemID.RottenChunk];
            Texture = TextureAssets.Item[ItemID.RottenChunk];
        }
    }
    
    public override void Update(ref ParticleRendererSettings settings)
    {
        base.Update(ref settings);
        
        Velocity.Y += 0.2f;
        if (LifetimeCompletionRatio < 0.5f)
        {
            Scale *= 0.97f;
            Opacity -= 0.04f;
        }
        Rotation += MathHelper.ToRadians(Velocity.X);
    }

    public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spritebatch)
    {
        Vector2 drawPosition = Position;

        spritebatch.Draw(Texture.Value, drawPosition - Main.screenPosition, null, AdjustDrawColorToLightingColor(DrawColor) * Opacity, Rotation, Texture.Size() * 0.5f, Scale, 0, 0f);
    }
}