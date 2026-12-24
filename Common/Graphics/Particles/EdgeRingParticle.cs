using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class EdgeRingParticle : BaseParticle
    {
        private static Asset<Texture2D> Texture => FargoTexture.AdditiveTextures.HardEdgeRing.Asset;
        public static int FadeTime => 15;
        public float ScaleMultipler;
        public static void Spawn(Vector2 position, Vector2 velocity, Color color, int lifetime, Vector2 scale, float rotation, float scaleMultiplier)
        {
            EdgeRingParticle p = GlobalParticlePools.EdgeRingParticlePool.RequestParticle();
            p.Position = position;
            p.Velocity = velocity;
            p.DrawColor = color;
            p.Lifetime = lifetime;
            p.Scale = scale * 0.05f;
            p.Rotation = rotation;
            p.ShouldDrawAdditively = true;
            p.ScaleMultipler = scaleMultiplier; 
            GlobalParticleSystem.AddParticleToSystem(p, Layering.DrawLayer.AfterDusts, true);
        }
        public override void Update(ref ParticleRendererSettings settings)
        {
            base.Update(ref settings);

            Opacity = Utils.GetLerpValue(Lifetime, Lifetime - FadeTime, Time, true);
            Scale *= ScaleMultipler;
        }
        public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(Texture.Value, Position - Main.screenPosition, null, AdjustColorToAlphaZero(DrawColor * Opacity), Rotation, Texture.Value.Size() / 2, Scale, SpriteEffects.None, 0f);
        }
    }
}
