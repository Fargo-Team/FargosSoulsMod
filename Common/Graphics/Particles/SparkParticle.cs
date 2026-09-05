using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class SparkParticle : Particle
    {
        public override string AtlasTextureName => "FargowiltasSouls.SparkParticle";
        public Color BloomColor;
        public readonly bool UseBloom;

        public override BlendState BlendState => BlendState.Additive;

        public SparkParticle(Vector2 worldPosition, Vector2 velocity, Color drawColor, float scale, int lifetime, bool useBloom = true, Color? bloomColor = null)
        {
            Position = worldPosition;
            Velocity = velocity;
            DrawColor = drawColor;
            Scale = new(scale);
            Lifetime = lifetime;
            UseBloom = useBloom;
            bloomColor ??= Color.White;
            BloomColor = bloomColor.Value;
            Rotation = Velocity.ToRotation() + MathHelper.PiOver2;
        }
        public SparkParticle(Vector2 worldPosition, Vector2 velocity, Color drawColor, Vector2 scale, int lifetime, bool useBloom = true, Color? bloomColor = null)
        {
            Position = worldPosition;
            Velocity = velocity;
            DrawColor = drawColor;
            Scale = scale;
            Lifetime = lifetime;
            UseBloom = useBloom;
            bloomColor ??= Color.White;
            BloomColor = bloomColor.Value;
            Rotation = Velocity.ToRotation() + MathHelper.PiOver2;
        }
        public override void Update()
        {
            // Shrink, fade, and slow over time.
            Velocity *= 0.95f;
            Scale *= 0.95f;
            Opacity = FargoSoulsUtil.SineInOut(1f - LifetimeRatio);
            Rotation = Velocity.ToRotation() + MathHelper.PiOver2;

            if (RotationSpeed != 0)
                Velocity = Velocity.RotateTowards(Velocity.ToRotation() + RotationSpeed, 0.02f);
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            Vector2 scale = new Vector2(0.5f, 1.6f) * Scale;
            spriteBatch.Draw(Texture, Position - Main.screenPosition, null, DrawColor * Opacity, Rotation, null, scale, 0);
            spriteBatch.Draw(Texture, Position - Main.screenPosition, null, DrawColor * Opacity, Rotation, null, scale * new Vector2(0.45f, 1f), 0);

            if (UseBloom)
                spriteBatch.Draw(Texture, Position - Main.screenPosition, null, BloomColor * 0.5f * Opacity, Rotation, null, scale, 0);
        }
    }
}
