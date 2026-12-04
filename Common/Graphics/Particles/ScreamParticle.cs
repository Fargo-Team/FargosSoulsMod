 
using FargowiltasSouls.Core;
using Luminance.Assets;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoMod.Core.Platforms;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class ScreamParticle : Particle
    {
        public override string AtlasTextureName => "FargowiltasSouls.ScorchParticle";

        public float ScaleModifier;
        public float BurstScale;
        public BurstSettings Settings;

        public struct BurstSettings(float speed, float maxScale, float opacity)
        {
            public float Speed = speed;
            public float MaxScale = maxScale;
            public float Opacity = opacity;
        }

        public ScreamParticle(Vector2 position, int lifetime, float scaleModifier, BurstSettings settings)
        {
            Position = position;
            Lifetime = lifetime;
            ScaleModifier = scaleModifier;
            Settings = settings;
        }

        public override void Update()
        {
            Opacity = Settings.Opacity;
            Scale = Vector2.One * ScaleModifier;

            BurstScale += Settings.Speed;
            if (BurstScale >= Settings.MaxScale)
                BurstScale = 0;
        }
    }

    public class ScreamParticleRenderer : ManualParticleRenderer<ScreamParticle>
    {
        public static RenderTarget2D RenderTarget;
        public int Count => Particles.Count;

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

        public override void RenderParticles()
        {
            var spriteBatch = Main.spriteBatch;
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            foreach (var particle in Particles)
            {   
                if (!ClientConfig.Instance.PhotosensitivityMode)
                    DrawParticle(particle, spriteBatch);
            }

            spriteBatch.End();
        }

        private void DrawParticle(ScreamParticle particle, SpriteBatch spriteBatch)
        {
            var texture = MiscTexturesRegistry.ChromaticBurst.Value;
            Vector2 origin = texture.Size() * 0.5f;

            spriteBatch.Draw(texture, particle.Position - Main.screenPosition, null, Color.White * particle.Settings.Opacity, 0, origin, particle.BurstScale, SpriteEffects.None, 0);
        }

        private void PrepareRenderTarget(GameTime gameTime)
        {
            var instance = ModContent.GetInstance<ScreamParticleRenderer>();
            if (instance?.Particles.Count == 0)
                return;

            var graphicDevice = Main.instance.GraphicsDevice;
            var spriteBatch = Main.spriteBatch;

            graphicDevice.SetRenderTarget(RenderTarget);
            graphicDevice.Clear(Color.Transparent);

            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.ZoomMatrix);

            foreach (var particle in Particles)
            {
                Texture2D texture = FargoTexture.AdditiveTextures.BloomParticle.Asset.Value;
                spriteBatch.Draw(texture, particle.Position - Main.screenPosition, null, Color.White, 0, texture.Size() * 0.5f, particle.Scale, SpriteEffects.None, 0);
            }

            spriteBatch.End();
        }
    }
}
