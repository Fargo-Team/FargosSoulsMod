using Luminance.Core.Graphics;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class LifelightLeaf : Particle
    {
        public override string AtlasTextureName => "FargowiltasSouls.ScorchParticle";
        public override BlendState BlendState => BlendState.Additive;
        public static int FadeTime => 15;

        public LifelightLeaf(int time, Vector2 position, Vector2 velocity, float scale)
        {
            Lifetime = time;
            Position = position;
            Velocity = velocity;
            DrawColor = Color.Yellow;
            Scale = Vector2.One * scale;
        }

        public override void Update()
        {
            Opacity = Utils.GetLerpValue(Lifetime, Lifetime - FadeTime, Time, true);

            if (Collision.SolidCollision(Position, (int)(Texture.Width * Scale.X), (int)(Texture.Height * Scale.X)))
                Velocity *= 0.25f;

            else
            {
                Velocity.X += Main.windSpeedCurrent * 0.1f;
                Velocity.Y += 0.01f;
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(Texture, Position - Main.screenPosition, null, DrawColor * 0.6f * Opacity, Rotation, null, Scale, SpriteEffects.None);
        }
    }
}
