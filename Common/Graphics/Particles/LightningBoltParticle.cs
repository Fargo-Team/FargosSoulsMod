
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class LightningBoltParticle : BaseParticle
    {
        private static Asset<Texture2D> Texture => Core.AssetReferences.Common.Graphics.Particles.ParticleTextures.LightningBoltParticle.Asset;
        public static int FrameCount => 4;
        public Rectangle Frame;

        public static void Spawn(Vector2 position, Vector2 velocity, Color color, int lifeTime, Vector2 scale, float rotation = 0)
        {
            LightningBoltParticle p = GlobalParticlePools.LightningBoltParticlePool.RequestParticle();
            p.Position = position;
            p.Velocity = velocity;
            p.DrawColor = color;
            p.Lifetime = lifeTime;
            p.Scale = scale;
            p.Opacity = 1;
            p.Rotation = rotation;

            const int frameLength = 125;
            p.Frame = new(0, Main.rand.Next(FrameCount) * frameLength, frameLength, frameLength);
            p.Rotation = Main.rand.NextFloat(MathHelper.TwoPi);
            GlobalParticleSystem.AddParticleToSystem(p, Layering.DrawLayer.AfterDusts, true);
        }
        public override void Update(ref ParticleRendererSettings settings)
        {
            base.Update(ref settings);

            Opacity = MathF.Sin(Time * MathHelper.Pi / Lifetime);
            Scale = new Vector2(1.5f, 0.25f) * 2f;
            DrawColor *= 1.025f;
        }
        public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch)
        {
            var bloom = FargoTexture.AdditiveTextures.BloomParticle.Asset.Value;
            Vector2 origin = bloom.Size() / 2;

            SpriteEffects direction = Direction == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            spriteBatch.Draw(bloom, Position - Main.screenPosition, null, AdjustColorToAlphaZero(DrawColor) * Opacity * 0.65f, Rotation, origin, Scale * 2.5f, SpriteEffects.None, 0f);

            spriteBatch.Draw(Texture.Value, Position - Main.screenPosition, Frame, DrawColor * Opacity, Rotation, Frame.Size() / 2, Scale, direction, 0f);
        }
    }
}
