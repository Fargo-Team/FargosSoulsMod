using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class LifelightLeaf : BaseParticle
    {
        private static Asset<Texture2D> Texture => Core.AssetReferences.Common.Graphics.Particles.ParticleTextures.ScorchParticle.Asset;
        public static int FadeTime => 15;

        public static void Spawn(int time, Vector2 position, Vector2 velocity, float scale)
        {
            LifelightLeaf p = GlobalParticlePools.LifelightLeafPool.RequestParticle();
            p.Lifetime = time;
            p.Position = position;
            p.Velocity = velocity;
            p.DrawColor = Color.Yellow;
            p.Scale = Vector2.One * scale;
            GlobalParticleSystem.AddParticleToSystem(p, Layering.DrawLayer.AfterDusts, true);
        }
        public override void Update(ref ParticleRendererSettings settings)
        {
            base.Update(ref settings);

            Opacity = Utils.GetLerpValue(Lifetime, Lifetime - FadeTime, Time, true);

            if (Collision.SolidCollision(Position, (int)(Texture.Value.Width * Scale.X), (int)(Texture.Value.Height * Scale.X)))
                Velocity *= 0.25f;

            else
            {
                Velocity.X += Main.windSpeedCurrent * 0.1f;
                Velocity.Y += 0.01f;
            }
        }
        public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(Texture.Value, Position - Main.screenPosition, null, AdjustColorToAlphaZero(DrawColor) * 0.6f * Opacity, Rotation, Texture.Value.Size() / 2, Scale, SpriteEffects.None, 0f);
        }
    }
}
