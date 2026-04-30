using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class CloudParticle : Particle
    {
        public override string AtlasTextureName => "FargowiltasSouls.CloudParticle";
        public override BlendState BlendState => BlendState.AlphaBlend;
        public override int FrameCount => 5;

        public int FrameY;
        public float FrameCounter;
        public float GrowRate;

        public CloudParticle(Vector2 position, Vector2 velocity, Color color, int lifeTime, Vector2 scale, float growRate)
        {
            Position = position;
            Velocity = velocity;
            DrawColor = color;
            Lifetime = lifeTime;
            Scale = scale;
            GrowRate = growRate;

            float speedMax = 0.25f;
            int side = Main.rand.NextBool() ? 1 : -1;
            RotationSpeed = Main.rand.NextFloat(0.15f, speedMax) * side;
        }

        public override void Update()
        {
            Velocity *= 0.96f;
            Opacity = 1 - LifetimeRatio;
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

        public override void Draw(SpriteBatch spriteBatch)
        {
            int height = Texture.Frame.Height / FrameCount;
            Frame = new(0, FrameY * height, Texture.Frame.Width, height);

            spriteBatch.Draw(Texture, Position - Main.screenPosition, Frame, DrawColor * Opacity, Rotation, null, Scale, SpriteEffects.None);
        }
    }
}
