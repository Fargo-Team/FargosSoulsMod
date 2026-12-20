
using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Graphics.Renderers;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class ScreamParticle : BaseParticle
    {
        private static Asset<Texture2D> Texture => AssetReferences.Common.Graphics.Particles.ParticleTextures.ScorchParticle.Asset;
        public float ScaleModifier;
        public float BurstScale;
        public BurstSettings Settings;

        public struct BurstSettings(float speed, float maxScale, float opacity)
        {
            public float Speed = speed;
            public float MaxScale = maxScale;
            public float Opacity = opacity;
        }
        public override void FetchFromPool()
        {
            base.FetchFromPool();
        }
        public void SetTypeInfo(Vector2 position, int lifetime, float scaleModifier, BurstSettings settings)
        {
            Position = position;
            Lifetime = lifetime;
            ScaleModifier = scaleModifier;
            Settings = settings;
            ShouldDrawAdditively = false;
        }
        public static void EasySpawn(Vector2 position, int lifetime, float scaleModifier, BurstSettings settings)
        {
            ScreamParticle p = GlobalParticlePools.ScreamParticlePool.RequestParticle();
            p.SetTypeInfo(position, lifetime, scaleModifier, settings);
            GlobalParticleSystem.AddParticleToSystem(p, Layering.DrawLayer.AfterNPCs, false);
        }

        public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch)
        {
        }
        public override void Update(ref ParticleRendererSettings settings)
        {
            Opacity = Settings.Opacity;
            Scale = Vector2.One * ScaleModifier;
            BossScreamRenderer.Active = true;
            BurstScale += Settings.Speed;
            if (BurstScale >= Settings.MaxScale)
                BurstScale = 0;
            base.Update(ref settings);
        }
    }

    public class ScreamParticleRenderer : ManualParticleHandler<ScreamParticle>
    {
        public static RenderTarget2D RenderTarget;
        public override void Load()
        {
            if (!Main.dedServ)
            {
                var gd = Main.graphics.GraphicsDevice;
                Main.QueueMainThreadAction(() =>
                {
                    RenderTarget = new RenderTarget2D(gd, (int)gd.Viewport.Width, (int)gd.Viewport.Height);
                    Main.OnPreDraw += PrepareRenderTarget;
                });
            }
        }

        public override void Unload()
        {   
            if (!Main.dedServ)
            {
                Main.QueueMainThreadAction(() =>
                {
                    RenderTarget.Dispose();
                    Main.OnPreDraw -= PrepareRenderTarget;
                });
            }
        }
        public override void DrawParticles(SpriteBatch spriteBatch, DrawLayer layer, ref ParticleRendererSettings settings)
        {
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            if (_particlesByDrawLayer.ContainsKey(layer))
            {
                foreach (ScreamParticle particle in _particlesByDrawLayer[layer])
                {
                    if (!ClientConfig.Instance.PhotosensitivityMode)
                        DrawParticle(particle, spriteBatch);
                }
            }
            spriteBatch.End();
        }

        private void DrawParticle(ScreamParticle particle, SpriteBatch spriteBatch)
        {
            var texture = FargoTexture.AdditiveTextures.ChromaticBurst.Asset.Value;
            Vector2 origin = texture.Size() * 0.5f;
            //Main.NewText(Main.time);
            spriteBatch.Draw(texture, particle.Position - Main.screenPosition, null, Color.White * particle.Settings.Opacity, 0, origin, particle.BurstScale, SpriteEffects.None, 0);
        }

        private void PrepareRenderTarget(GameTime gameTime)
        {
            //var instance = ModContent.GetInstance<ScreamParticleRenderer>();
            if (!BossScreamRenderer.Active)
                return;

            var graphicDevice = Main.instance.GraphicsDevice;
            var spriteBatch = Main.spriteBatch;

            graphicDevice.SetRenderTarget(RenderTarget);
            graphicDevice.Clear(Color.Transparent);

            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.ZoomMatrix);

            foreach (List<IParticle> particleList in _particlesByDrawLayer.Values)
            {
                foreach (ScreamParticle particle in particleList)
                {
                    Texture2D texture = FargoTexture.AdditiveTextures.BloomParticle.Asset.Value;
                    spriteBatch.Draw(texture, particle.Position - Main.screenPosition, null, Color.White, 0, texture.Size() * 0.5f, particle.Scale, SpriteEffects.None, 0);
                }
            }

            spriteBatch.End();
        }
    }
}
