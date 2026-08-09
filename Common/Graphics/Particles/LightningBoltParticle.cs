using FargowiltasSouls.Assets.Textures;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class LightningBoltParticle : Particle
    {
        public override string AtlasTextureName => "FargowiltasSouls.LightningBoltParticle";
        public override BlendState BlendState => BlendState.Additive;
        public override int FrameCount => 4;

        public LightningBoltParticle(Vector2 position, Vector2 velocity, Color color, int lifeTime, Vector2 scale)
        {
            Position = position;
            Velocity = velocity;
            DrawColor = color;
            Lifetime = lifeTime;
            Scale = scale;
            Opacity = 1;

            const int frameLength = 125;
            Frame = new(0, Main.rand.Next(FrameCount) * frameLength, frameLength, frameLength);
            Rotation = Main.rand.NextFloat(MathHelper.TwoPi);
        }

        public override void Update()
        {
            if (Time >= Lifetime - 10)
                Opacity *= 0.965f;

            Velocity *= 0.965f;
            Rotation = Velocity.ToRotation();
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            var bloom = FargoAssets.BloomParticleTexture.Value;
            Vector2 origin = bloom.Size() / 2;

            spriteBatch.Draw(bloom, Position - Main.screenPosition, null, DrawColor * Opacity * 0.65f, Rotation, origin, Scale * 3, SpriteEffects.None, 0);
            base.Draw(spriteBatch);
        }
    }
}
