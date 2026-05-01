using Daybreak.Common.Rendering;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent.Biomes.Desert;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class SmokeCloudParticle : Particle
    {
        public override string AtlasTextureName => "FargowiltasSouls.SandParticle";
        public override BlendState BlendState => BlendState.Additive;
        

        public float ScaleGrowRate;
        public float RotationDirection;

        public SmokeCloudParticle(Vector2 position, Vector2 velocity, Color color, int lifeTime, float scale, float growRate)
        {
            Position = position;
            Velocity = velocity;
            DrawColor = color;
            Lifetime = lifeTime;
            Scale = new(scale, scale);
            ScaleGrowRate = growRate;
            Rotation = Main.rand.NextFloat(MathF.Tau);
            RotationDirection = Main.rand.NextBool() ? 1 : -1;
        }

        public SmokeCloudParticle(Vector2 position, Vector2 velocity, Color color, int lifeTime, Vector2 scale, float growRate)
        {
            Position = position;
            Velocity = velocity;
            DrawColor = color;
            Lifetime = lifeTime;
            Scale = scale;
            ScaleGrowRate = growRate;
            Rotation = Main.rand.NextFloat(MathF.Tau);
            RotationDirection = Main.rand.NextBool() ? 1 : -1;
        }

        public override void Update()
        {
            Rotation += RotationDirection * Velocity.Length() / 100f;
            Velocity *= 0.965f;
            Opacity = 1 - LifetimeRatio;
            Scale *= 1.025f * ScaleGrowRate;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(Texture, Position - Main.screenPosition, Frame, DrawColor * Opacity * 0.7f, Rotation, null, Scale * 0.4f, Direction.ToSpriteDirection());
        }
    }
    public sealed class SandParticleRenderer : ManualParticleRenderer<SmokeCloudParticle>
    {
        private static AtlasTexture? texture;
        public override void RenderParticles()
        {
            texture ??= AtlasManager.GetTexture("FargowiltasSouls.SandParticle");
            SpriteBatch spriteBatch = Main.spriteBatch;

            ManagedShader pixShader = ShaderManager.GetShader("FargowiltasSouls.Pixelate");
            pixShader.TrySetParameter("pixelSize", 0.5f);
            pixShader.TrySetParameter("textureSize", texture.Size);

            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, pixShader.WrappedEffect, Main.GameViewMatrix.TransformationMatrix);

            foreach (var particle in Particles)
            {
                particle.Draw(spriteBatch);
            }

            spriteBatch.End();
        }
    }
}
