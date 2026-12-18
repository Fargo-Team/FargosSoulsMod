using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class AlphaBloomParticle : BaseParticle
    {
        private static Asset<Texture2D> Texture => Core.AssetReferences.Common.Graphics.Particles.ParticleTextures.AlphaBloom.Asset;
        public Vector2 StartScale;

        public Vector2 EndScale;

        public Color BloomColor;

        public bool UseBloom;


        /// <summary>
        /// The scale for a texture of size 100x100px.
        /// </summary>
        public virtual Vector2 DrawScale => Scale * 0.3f;
        public static void Spawn(Vector2 position, Vector2 velocity, Color drawColor, Vector2 startScale, Vector2 endScale, int lifetime, bool useExtraBloom = false, Color? extraBloomColor = null)
        {
            AlphaBloomParticle p = GlobalParticlePools.AlphaBloomParticlePool.RequestParticle();
            p.Position = position;
            p.Velocity = velocity;
            p.DrawColor = drawColor;
            p.Scale = p.StartScale = startScale;
            p.EndScale = endScale;
            p.Lifetime = lifetime;
            p.UseBloom = useExtraBloom;
            p.ShouldDrawAdditively = true;
            
            extraBloomColor ??= Color.White;

            p.BloomColor = extraBloomColor.Value;
            GlobalParticleSystem.AddParticleToSystem(p, Layering.DrawLayer.AfterDusts);
        }
        public override void Update(ref ParticleRendererSettings settings)
        {
            base.Update(ref settings);

            Opacity = MathHelper.Lerp(1f, 0f, FargoSoulsUtil.SineInOut(LifetimeCompletionRatio));
            Scale = Vector2.Lerp(StartScale, EndScale, FargoSoulsUtil.SineInOut(LifetimeCompletionRatio));
            Velocity *= 0.98f;
        }
        public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch)
        {
            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            Color drawColor = ShouldDrawAdditively ? AdjustColorToAlphaZero(DrawColor * Opacity) : DrawColor * Opacity;
            Color bloomColor = ShouldDrawAdditively ? AdjustColorToAlphaZero(BloomColor * 0.4f * Opacity) : BloomColor * 0.4f * Opacity;

            SpriteEffects direction = Direction == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(Texture.Value, Position - Main.screenPosition, null, drawColor, Rotation, Texture.Value.Size() / 2, DrawScale, direction, 0f);

            if (UseBloom)
                spriteBatch.Draw(Texture.Value, Position - Main.screenPosition, null, bloomColor, Rotation, Texture.Value.Size() / 2, DrawScale * 0.66f, direction, 0f);

            spriteBatch.ResetToDefault();
        }
    }
}
