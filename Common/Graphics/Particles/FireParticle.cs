using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class FireParticle : BaseParticle
    {
        private static Asset<Texture2D> Texture => Core.AssetReferences.Common.Graphics.Particles.ParticleTextures.FireA.Asset;
        public int Variant;

        public Asset<Texture2D> AltTexture => Core.AssetReferences.Common.Graphics.Particles.ParticleTextures.FireB.Asset;

        public int FrameCount => 6;


        public float extraRotation;
        public bool InvertOpacity;

        public static void Spawn(Vector2 position, Vector2 velocity, Color color, int lifetime, float scale, bool invertOpacity)
        {
            FireParticle p = GlobalParticlePools.FireParticlePool.RequestParticle();
            p.Position = position;
            p.Velocity = velocity;
            p.DrawColor = color;
            p.Scale = new Vector2(0.8f, 1f) * scale;
            p.Variant = Main.rand.Next(2);
            p.Lifetime = lifetime;
            p.extraRotation = Main.rand.NextFloat(-MathHelper.PiOver4, MathHelper.PiOver4) * 1.3f;
            p.InvertOpacity = invertOpacity;
            GlobalParticleSystem.AddParticleToSystem(p, Layering.DrawLayer.AfterDusts, true);
        }
        public override void Update(ref ParticleRendererSettings settings)
        {
            base.Update(ref settings);

            Rotation = Velocity.ToRotation() + MathHelper.PiOver2 + extraRotation;

            if (LifetimeCompletionRatio < 0.2f)
                Scale += Vector2.One * 0.01f;
            else
                Scale *= 0.975f;

            Velocity *= 0.9f;
            Opacity = Utils.GetLerpValue(0f, 0.28f, LifetimeCompletionRatio, true);
            if (InvertOpacity)
                Opacity = 1f - Opacity;
        }
        public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch)
        {
            var texture = Variant % 2 == 0 ? AltTexture.Value : Texture.Value;

            int overallFrame = (int)MathF.Round(MathHelper.Lerp(0f, 35f, MathF.Pow(LifetimeCompletionRatio, 0.4f)));
            int width = 341;
            int height = 341;
            Rectangle frame = new(width * (overallFrame % 6), height * (overallFrame / 6), width, height);

            float x = MathHelper.Clamp(frame.X + texture.Bounds.X, texture.Bounds.X, texture.Bounds.X + texture.Bounds.Width - width);
            float y = MathHelper.Clamp(frame.Y + texture.Bounds.Y, texture.Bounds.Y, texture.Bounds.Y + texture.Bounds.Height - height);
            Rectangle frameOnAtlas = new((int)x, (int)y, width, height);
            Vector2 origin = frameOnAtlas.Size() * 0.5f;

            spriteBatch.Draw(texture, Position - Main.screenPosition, frameOnAtlas, AdjustColorToAlphaZero(DrawColor) * Opacity, Rotation, origin, Scale, 0, 0f);
        }
    }
}
