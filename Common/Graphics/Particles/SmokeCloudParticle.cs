using Daybreak.Common.Rendering;
using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles.ParticleTypes
{
    public class SmokeCloudParticle : BaseParticle
    {
        private static Asset<Texture2D> SmokeCloudParticleTexture => AssetReferences.Common.Graphics.Particles.ParticleTextures.SandParticle.Asset;
        public float ScaleGrowRate;
        public float RotationDirection;
        public override void FetchFromPool()
        {
            base.FetchFromPool();

        }
        public void SetTypeInfo(Vector2 position, Vector2 velocity, Color color, int lifeTime, float scale, float growRate)
        {
            Position = position;
            Velocity = velocity;
            DrawColor = color;
            Lifetime = lifeTime;
            Time = 0;
            Scale = new(scale, scale);
            ScaleGrowRate = growRate;
            Rotation = Main.rand.NextFloat(MathF.Tau);
            RotationDirection = Main.rand.NextBool() ? 1 : -1;
            ShouldDrawAdditively = true;
        }
        public void SetTypeInfo(Vector2 position, Vector2 velocity, Color color, int lifeTime, Vector2 scale, float growRate)
        {
            Position = position;
            Velocity = velocity;
            DrawColor = color;
            Lifetime = lifeTime;
            Time = 0;
            Scale = scale;
            ScaleGrowRate = growRate;
            Rotation = Main.rand.NextFloat(MathF.Tau);
            RotationDirection = Main.rand.NextBool() ? 1 : -1;
            ShouldDrawAdditively = true;

        }

        public override void Update(ref ParticleRendererSettings settings)
        {
            base.Update(ref settings);
            Rotation += RotationDirection * Velocity.Length() / 100f;
            Velocity *= 0.965f;
            Opacity = 1 - LifetimeCompletionRatio;
            Scale *= 1.025f * ScaleGrowRate;
        }
        public static void EasySpawn(Vector2 pos, Vector2 vel, Color color, int lifeTime, float scale, float growRate)
        {
            SmokeCloudParticle p = GlobalParticlePools.SmokeCloudParticlePool.RequestParticle();
            p.SetTypeInfo(pos, vel, color, lifeTime, scale, growRate);
            GlobalParticleSystem.AddParticleToSystem(p, Layering.DrawLayer.BeforeNPCs, true);
        }

        public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch)
        {
            SpriteEffects direction = Direction == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(SmokeCloudParticleTexture.Value, Position + settings.AnchorPosition, null, AdjustDrawColorToLightingColor(DrawColor) * Opacity * 0.7f, Rotation, SmokeCloudParticleTexture.Size()/2, Scale * 0.4f, direction, 0);
        }
    }
    public sealed class SandParticleRenderer : ManualParticleHandler<SmokeCloudParticle>
    {
        private static Asset<Texture2D> texture;
        private static Core.WrapperShaderData<ShaderEffect.Pixelate.Parameters> Pixelate;
        public override void DrawParticles(SpriteBatch spriteBatch, DrawLayer layer, ref ParticleRendererSettings settings)
        {
            texture ??= AssetReferences.Common.Graphics.Particles.ParticleTextures.SandParticle.Asset;

            Pixelate ??= ShaderEffect.Pixelate.CreateAutoloadPass();
            Pixelate.Parameters.pixelSize = 0.5f;
            Pixelate.Parameters.textureSize = texture.Size();

            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, Pixelate.Shader, Main.GameViewMatrix.TransformationMatrix);
            Pixelate.Apply();
            if (_particlesByDrawLayer.ContainsKey(layer))
            {
                foreach (var particle in _particlesByDrawLayer[layer])
                {
                    particle.Draw(ref settings, spriteBatch);
                }
            }
            spriteBatch.End();
        }
    }
}
