using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class FeatherParticle : Particle
    {
        public override string AtlasTextureName => "FargowiltasSouls.FeatherParticle";
        public Color BloomColor;
        public readonly bool UseBloom;

        public override BlendState BlendState => BlendState.AlphaBlend;

        public FeatherParticle(Vector2 worldPosition, Vector2 velocity, Color drawColor, float scale, int lifetime, bool useBloom = false, Color? bloomColor = null)
        {
            Position = worldPosition;
            Velocity = velocity;
            DrawColor = drawColor;
            Scale = new(scale);
            Lifetime = lifetime;
            UseBloom = useBloom;
            bloomColor ??= Color.White;
            BloomColor = bloomColor.Value;
            Rotation = Velocity.ToRotation() + MathHelper.PiOver2 + Main.rand.NextFloat(0, 3.14f);
        }
        static int StartShrinkTime = 20;
        static int StartSlowTime = 30;
        public override void Update()
        {
            if (Time > StartSlowTime)
            {
                Velocity.X *= 0.96f;
                if (Velocity.Y < 2) Velocity.Y += 0.2f;
                if (Velocity.Y > 2) Velocity.Y *= 0.96f;
            }
            if (Time > Lifetime - StartShrinkTime)
            {
                Scale *= 0.96f;
                //DrawColor *= 0.9f;
                BloomColor *= 0.96f;
            }
            Rotation += MathHelper.ToRadians(Velocity.Length() / 3);
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            //Vector2 scale = new Vector2(0.5f, 1.6f) * Scale;
            Color color = Lighting.GetColor(Position.ToTileCoordinates(), DrawColor);
            spriteBatch.Draw(Texture, Position - Main.screenPosition, null, color * Opacity, Rotation, null, Scale, 0);
            spriteBatch.Draw(Texture, Position - Main.screenPosition, null, color * Opacity, Rotation, null, Scale * new Vector2(0.45f, 1f), 0);

            if (UseBloom)
                spriteBatch.Draw(Texture, Position - Main.screenPosition, null, BloomColor * 0.5f * Opacity, Rotation, null, Scale, 0);
        }
    }
}
