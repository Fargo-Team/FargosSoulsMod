using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class FlameParticle : Particle
    {
        public override string AtlasTextureName => "FargowiltasSouls.FlameParticle";
        public readonly bool UseBloom;
        public Color BloomColor;
        public float DegradationSpeed;
        public bool RotateToVelocity;
        public override int FrameCount => 6;
        public int FrameCounter;
        public int CurrentFrame;
        public override BlendState BlendState => BlendState.Additive;
        public FlameParticle(Vector2 worldPosition, Vector2 velocity, Color drawColor, float scale, int lifetime, float degradationSpeed = 0.95f, bool rotateToVelocity = false, bool useBloom = true, Color? bloomColor = null)
        {
            Position = worldPosition;
            Velocity = velocity;
            DrawColor = drawColor;
            Scale = new(scale);
            Lifetime = lifetime;
            UseBloom = useBloom;
            bloomColor ??= Color.White;
            BloomColor = bloomColor.Value;
            DegradationSpeed = degradationSpeed;
            RotateToVelocity = rotateToVelocity;

            CurrentFrame = Main.rand.Next(FrameCount + 1);
        }

        public override void Update()
        {
            float degredation = LifetimeRatio >= 0.5f ? DegradationSpeed : 0.99f;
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

        public override void Draw(SpriteBatch spriteBatch)
        {
            int width = 48;
            int height = 64;
            Frame = new(0, CurrentFrame * height, width, height - 8);

            Vector2 offset = Vector2.UnitY * 4;

            spriteBatch.Draw(Texture, Position - Main.screenPosition + offset, Frame, DrawColor * Opacity, Rotation, null, Scale, SpriteEffects.None);

            if (UseBloom)
                spriteBatch.Draw(Texture, Position - Main.screenPosition + offset, Frame, BloomColor * 0.5f * Opacity, Rotation, null, Scale, SpriteEffects.None);
        }
    }
}