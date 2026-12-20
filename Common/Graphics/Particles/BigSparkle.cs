using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class BigSparkle : BaseParticle
    {
        private static Asset<Texture2D> Texture => Core.AssetReferences.Common.Graphics.Particles.ParticleTextures.BigSparkle.Asset;
        private static Asset<Texture2D> BloomTexture => Core.AssetReferences.Common.Graphics.Particles.ParticleTextures.Bloom.Asset;
        public bool UseBloom;

        public Color BloomColor;
        public float RotationSpeed;
        public static void Spawn(Vector2 worldPosition, Vector2 velocity, Color drawColor, float scale, int lifetime, float rotation = 0f, float rotationSpeed = 0f, bool useBloom = true, Color? bloomColor = null)
        {
            BigSparkle p = GlobalParticlePools.BigSparklePool.RequestParticle();
            p.Position = worldPosition;
            p.Velocity = velocity;
            p.DrawColor = drawColor;
            p.Scale = new(scale);
            p.Lifetime = lifetime;
            p.Rotation = rotation;
            p.RotationSpeed = rotationSpeed;
            p.UseBloom = useBloom;
            bloomColor ??= Color.White;
            p.BloomColor = bloomColor.Value;
            GlobalParticleSystem.AddParticleToSystem(p, Layering.DrawLayer.AfterDusts, true);
        }
        public override void Update(ref ParticleRendererSettings settings)
        {
            base.Update(ref settings);

            Opacity = Utils.GetLerpValue(Lifetime, Lifetime - 20, Time, true);
            Velocity *= 0.99f;
        }
        public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch)
        {
            if (UseBloom)
            {
                spriteBatch.Draw(BloomTexture.Value, Position - Main.screenPosition, null, BloomColor with { A = 0 } * 0.5f * Opacity, 0f, BloomTexture.Value.Size() / 2, Scale * 0.17f, SpriteEffects.None, 0f);
            }


            spriteBatch.Draw(Texture.Value, Position - Main.screenPosition, null, DrawColor with { A = 0 } * Opacity, Rotation, Texture.Value.Size() / 2, Scale, SpriteEffects.None, 0f);

            if (UseBloom)
                spriteBatch.Draw(Texture.Value, Position - Main.screenPosition, null, BloomColor with { A = 0 } * 0.5f * Opacity, Rotation, Texture.Value.Size() / 2, Scale, SpriteEffects.None, 0f);
        }
    }
}
