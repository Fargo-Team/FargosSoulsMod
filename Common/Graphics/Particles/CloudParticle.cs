using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class CloudParticle : BaseParticle
    {
        private static Asset<Texture2D> Texture => Core.AssetReferences.Common.Graphics.Particles.ParticleTextures.CloudParticle.Asset;
        public int FrameCount => 5;

        public int FrameY;
        public float FrameCounter;
        public float GrowRate;
        public float RotationSpeed;
        public static void Spawn(Vector2 position, Vector2 velocity, Color color, int lifeTime, Vector2 scale, float growRate, float rotation = 0, float? rotationSpeed = null)
        {
            CloudParticle p = GlobalParticlePools.CloudParticlePool.RequestParticle();
            p.Position = position;
            p.Velocity = velocity;
            p.DrawColor = color;
            p.Lifetime = lifeTime;
            p.Scale = scale;
            p.GrowRate = growRate;
            p.Rotation = rotation;

            if (!rotationSpeed.HasValue)
            {
                float speedMax = 0.25f;
                int side = Main.rand.NextBool() ? 1 : -1;
                p.RotationSpeed = Main.rand.NextFloat(0.15f, speedMax) * side;
            }
            else
                p.RotationSpeed = rotationSpeed.Value;

            GlobalParticleSystem.AddParticleToSystem(p, Layering.DrawLayer.AfterDusts, true);
        }
        public override void Update(ref ParticleRendererSettings settings)
        {
            base.Update(ref settings);

            Velocity *= 0.96f;
            Opacity = 1 - LifetimeCompletionRatio;
            Opacity *= 0.4f;
            Scale += Vector2.One * 0.025f * GrowRate;

            Rotation += RotationSpeed;

            // TODO:
            // it's not worky
            // WHY NOT YOU STUPID BASTARD

            //if (++FrameCounter > 5)
            //{
            //    FrameCounter = 0;
            //    FrameY = ++FrameY % FrameCount;
            //}
        }
        public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch)
        {
            int height = Texture.Value.Height / FrameCount;
            var Frame = new Rectangle(0, FrameY * height, Texture.Value.Width, height);

            spriteBatch.Draw(Texture.Value, Position - Main.screenPosition, Frame, DrawColor * Opacity, Rotation, Frame.Size() / 2, Scale, SpriteEffects.None, 0f);
        }
    }
}
