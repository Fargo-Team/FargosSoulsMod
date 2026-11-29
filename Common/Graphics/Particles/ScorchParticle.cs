using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class ScorchParticle : Particle
    {
        public override string AtlasTextureName => "FargowiltasSouls.ScorchParticle";
        public override BlendState BlendState => base.BlendState;
        public static int FadeTime => 15;

        public bool Ambient;

        public ScorchParticle(Vector2 position, Vector2 velocity, Color color, int lifetime, float scale, bool ambient = true)
        {
            Position = position;
            Velocity = velocity;
            DrawColor = color;
            Lifetime = lifetime;
            Scale = Vector2.One * scale;
            Ambient = ambient;
        }

        public override void Update()
        {
            Opacity = Utils.GetLerpValue(Lifetime, Lifetime - FadeTime, Time, true);
            Rotation = Velocity.ToRotation() + MathHelper.PiOver2;

            if (Ambient)
            {
                Velocity.X *= 0.965f;
                Velocity.Y -= 0.15f;

                Position.X += Main.windSpeedCurrent * 6;
            }
            else
            {
                //Velocity += Velocity * 0.05f;
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(Texture, Position - Main.screenPosition, null, DrawColor * Opacity, Rotation, null, Scale, SpriteEffects.None);
        }
    }
}
