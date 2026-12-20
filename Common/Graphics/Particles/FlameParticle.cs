using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class FlameParticle : BaseParticle
    {
        private static Asset<Texture2D> Texture => Core.AssetReferences.Common.Graphics.Particles.ParticleTextures.FlameParticle.Asset;
        public bool UseBloom;
        public Color BloomColor;
        public float DegradationSpeed;
        public bool RotateToVelocity;
        public static int FrameCount => 6;
        public int FrameCounter;
        public int CurrentFrame;
        public Rectangle Frame;

        public static void Spawn(Vector2 worldPosition, Vector2 velocity, Color drawColor, float scale, int lifetime, float degradationSpeed = 0.95f, bool rotateToVelocity = false, bool useBloom = true, Color? bloomColor = null)
        {
            FlameParticle p = GlobalParticlePools.FlameParticlePool.RequestParticle();
            p.Position = worldPosition;
            p.Velocity = velocity;
            p.DrawColor = drawColor;
            p.Scale = new(scale);
            p.Lifetime = lifetime;
            p.UseBloom = useBloom;
            bloomColor ??= Color.White;
            p.BloomColor = bloomColor.Value;
            p.DegradationSpeed = degradationSpeed;
            p.RotateToVelocity = rotateToVelocity;

            p.CurrentFrame = Main.rand.Next(FrameCount);
            GlobalParticleSystem.AddParticleToSystem(p, Layering.DrawLayer.AfterDusts, true);
        }
        public override void Update(ref ParticleRendererSettings settings)
        {
            base.Update(ref settings);

            float degredation = LifetimeCompletionRatio >= 0.5f ? DegradationSpeed : 0.99f;
            Velocity.X *= degredation * degredation;
            Velocity.Y *= degredation;
            Scale *= degredation;
            Opacity *= degredation;
            if (Velocity.Y > -2f)
                Velocity.Y -= 0.15f;

            if (FrameCounter++ % 5 == 0)
            {
                CurrentFrame++;
                CurrentFrame %= FrameCount;
            }

            if (RotateToVelocity)
                Rotation = Velocity.ToRotation() - MathHelper.PiOver2;
        }
        public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch)
        {
            int width = 48;
            int height = 64;
            Frame = new(0, CurrentFrame * height, width, height - 8);

            Vector2 offset = Vector2.UnitY * 4;

            spriteBatch.Draw(Texture.Value, Position - Main.screenPosition + offset, Frame, AdjustColorToAlphaZero(DrawColor) * Opacity, Rotation, Frame.Size() / 2, Scale, SpriteEffects.None, 0f);

            if (UseBloom)
                spriteBatch.Draw(Texture.Value, Position - Main.screenPosition + offset, Frame, AdjustColorToAlphaZero(BloomColor) * 0.5f * Opacity, Rotation, Frame.Size() / 2, Scale, SpriteEffects.None, 0f);
        }
    }
}