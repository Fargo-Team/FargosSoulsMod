using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Core;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class ShockwaveParticle : Particle
    {
        public override string AtlasTextureName => "FargowiltasSouls.ShockwaveParticle";

        public float MaxSize;

        public ShockwaveParticle(Vector2 position, int lifeTime, float maxSize)
        {
            Position = position;
            Lifetime = lifeTime;
            MaxSize = maxSize;
        }

        public override void Update()
        {
            Scale = Vector2.Lerp(Vector2.Zero, Vector2.One * MaxSize, LifetimeRatio);
            Opacity = MathF.Sin(Time * MathHelper.Pi / Lifetime) * 0.6f;

            if (Scale.X >= MaxSize)
            {
                Scale.X = MaxSize;
                Scale.Y = MaxSize;
            }
        }
    }

    public class ShockwaveRenderer : ManualParticleRenderer<ShockwaveParticle>
    {
        public override void RenderParticles() { }

        internal static ManagedRenderTarget RenderTarget;

        public override void Load()
        {
            base.Load();

            On_Main.DrawDust += DrawLayerWithTarget;

            if (!Main.dedServ)
            {
                RenderTarget = new(true, ManagedRenderTarget.CreateScreenSizedTarget);
                RenderTargetManager.RenderTargetUpdateLoopEvent += PrepareRenderTarget;
            }
        }

        public override void Unload()
        {
            On_Main.DrawDust -= DrawLayerWithTarget;
        }

        private void PrepareRenderTarget()
        {
            var shockwaveInstance = ModContent.GetInstance<ShockwaveRenderer>();
            if (shockwaveInstance == null || shockwaveInstance.Particles?.Count <= 0)
                return;

            var graphicDevice = Main.instance.GraphicsDevice;
            var spriteBatch = Main.spriteBatch;

            graphicDevice.SetRenderTarget(RenderTarget);
            graphicDevice.Clear(Color.Transparent);

            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.ZoomMatrix);

            foreach (var particle in shockwaveInstance.Particles)
            {
                var texture = ModContent.Request<Texture2D>("FargowiltasSouls/Common/Graphics/Particles/ParticleTextures/ShockwaveParticle").Value; // actually store it somewhere?
                spriteBatch.Draw(texture, particle.Position - Main.screenPosition, null, Color.White * particle.Opacity, 0, texture.Size() * 0.5f, particle.Scale, SpriteEffects.None, 0);
            }

            spriteBatch.End();
        }

        private static void DrawLayerWithTarget(On_Main.orig_DrawDust orig, Main self)
        {
            orig(self);

            var shockwaveInstance = ModContent.GetInstance<ShockwaveRenderer>();
            if (shockwaveInstance.Particles?.Count <= 0 || ClientConfig.Instance.PhotosensitivityMode)
                return;

            ManagedScreenFilter filter = ShaderManager.GetFilter("FargowiltasSouls.ShockwaveDistort");
            filter.TrySetParameter("zoom", Main.GameViewMatrix.Zoom);
            filter.TrySetParameter("globalTime", Main.GlobalTimeWrappedHourly);
            filter.TrySetParameter("strength", 1);
            filter.SetTexture(RenderTarget, 1);
            filter.SetTexture(FargoAssets.TurbulentNoise, 2);
            filter.Activate();

            //var spriteBatch = Main.spriteBatch;
            //spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            //spriteBatch.Draw(RenderTarget, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), Color.White);
            //spriteBatch.End();
        }
    }
}
