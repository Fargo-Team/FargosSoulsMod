using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class ScorchParticle : BaseParticle
    {
        private static Asset<Texture2D> Texture => Core.AssetReferences.Common.Graphics.Particles.ParticleTextures.ScorchParticle.Asset;
        public static int FadeTime => 15;

        public bool Ambient;
        public static void Spawn(Vector2 position, Vector2 velocity, Color color, int lifetime, float scale, bool ambient = true)
        {
            ScorchParticle p = GlobalParticlePools.ScorchParticlePool.RequestParticle();
            p.Position = position;
            p.Velocity = velocity;
            p.DrawColor = color;
            p.Lifetime = lifetime;
            p.Scale = Vector2.One * scale;
            p.Ambient = ambient;
            GlobalParticleSystem.AddParticleToSystem(p, Layering.DrawLayer.AfterDusts, true);
        }
        public override void Update(ref ParticleRendererSettings settings)
        {
            base.Update(ref settings);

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
        public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(Texture.Value, Position - Main.screenPosition, null, DrawColor * Opacity, Rotation, Texture.Value.Size() / 2, Scale, SpriteEffects.None, 0f);
        }
    }
}
