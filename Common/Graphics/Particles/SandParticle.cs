using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class SandParticle : Particle
    {
        public override string AtlasTextureName => "FargowiltasSouls.SandParticle";
        public override BlendState BlendState => BlendState.Additive;

        public float ScaleGrowRate;

        public SandParticle(Vector2 position, Vector2 velocity, Color color, int lifeTime, float scale, float growRate)
        {
            Position = position;
            Velocity = velocity;
            DrawColor = color;
            Lifetime = lifeTime;
            Scale = new(scale, scale);
            ScaleGrowRate = growRate;
        }

        public SandParticle(Vector2 position, Vector2 velocity, Color color, int lifeTime, Vector2 scale, float growRate)
        {
            Position = position;
            Velocity = velocity;
            DrawColor = color;
            Lifetime = lifeTime;
            Scale = scale;
            ScaleGrowRate = growRate;
        }

        public override void Update()
        {
            Velocity *= 0.965f;
            Opacity = 1 - LifetimeRatio;
            Opacity *= 0.4f;
            Scale *= 1.025f * ScaleGrowRate;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);
        }
    }
}
