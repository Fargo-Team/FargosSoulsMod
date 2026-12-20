using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class HeartParticle : BaseParticle
    {
        private static Asset<Texture2D> Texture => Core.AssetReferences.Common.Graphics.Particles.ParticleTextures.HeartParticle.Asset;
        public Color BloomColor;
        public bool UseBloom;

        public static void Spawn(Vector2 worldPosition, Vector2 velocity, float rotation, Color drawColor, float scale, int lifetime, bool useBloom = true, Color? bloomColor = null)
        {
            HeartParticle p = GlobalParticlePools.HeartParticlePool.RequestParticle();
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
            //Rotation = Velocity.ToRotation() + MathHelper.PiOver2;
        }
        public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch)
        {
            Vector2 scale = Scale;
            spriteBatch.Draw(Texture.Value, Position - Main.screenPosition, null, DrawColor * Opacity, Rotation, Texture.Value.Size() / 2, scale, SpriteEffects.None, 0);
            //spriteBatch.Draw(Texture, Position - Main.screenPosition, null, DrawColor, Rotation, null, scale * new Vector2(0.45f, 1f), 0);

            if (UseBloom)
                spriteBatch.Draw(Texture.Value, Position - Main.screenPosition, null, BloomColor * 0.5f * Opacity, Rotation, Texture.Value.Size() / 2, scale, SpriteEffects.None, 0);
        }
    }
}
