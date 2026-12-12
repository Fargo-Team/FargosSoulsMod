using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class HexagonParticle : BaseParticle
    {
        private static Asset<Texture2D> Texture => Core.AssetReferences.Common.Graphics.Particles.ParticleTextures.HexagonParticle.Asset;
        public Color BloomColor;
        public bool UseBloom;

        public static void Spawn(Vector2 worldPosition, Vector2 velocity, float rotation, Color drawColor, float scale, int lifetime, bool useBloom = true, Color? bloomColor = null)
        {
            HexagonParticle p = GlobalParticlePools.HexagonParticlePool.RequestParticle();
            p.Position = worldPosition;
            p.Velocity = velocity;
            p.Rotation = rotation;
            p.DrawColor = drawColor;
            p.Scale = new(scale);
            p.Lifetime = lifetime;
            p.UseBloom = useBloom;
            bloomColor ??= Color.White;
            p.BloomColor = bloomColor.Value;
            GlobalParticleSystem.AddParticleToSystem(p, Layering.DrawLayer.AfterDusts, true);
        }
        public override void Update(ref ParticleRendererSettings settings)
        {
            base.Update(ref settings);

            Velocity *= 0.95f;
            Scale *= 0.95f;
            Opacity = FargoSoulsUtil.SineInOut(1f - LifetimeCompletionRatio);
            Rotation += Velocity.X * 0.2f;
        }
        public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(Texture.Value, Position - Main.screenPosition, null, AdjustColorToAlphaZero(DrawColor) * Opacity, Rotation, Texture.Value.Size() / 2, Scale, SpriteEffects.None, 0f);
            if (UseBloom)
                spriteBatch.Draw(Texture.Value, Position - Main.screenPosition, null, AdjustColorToAlphaZero(BloomColor) * 0.5f * Opacity, Rotation, Texture.Value.Size() / 2, Scale, SpriteEffects.None, 0f);
        }
    }
}
