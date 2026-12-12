
using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class ShockwaveParticle : BaseParticle
    {
        public override void FetchFromPool()
        {
            base.FetchFromPool();
        }

        public float MaxScale;
        public void SetTypeInfo(Vector2 position, int lifetime, float maxScale)
        {
            Opacity = 1;
            Position = position;
            Lifetime = lifetime;
            MaxScale = maxScale;
            ShouldDrawAdditively = false;
        }

        public static void EasySpawn(Vector2 position, int lifetime, float maxScale)
        {
            ShockwaveParticle p = GlobalParticlePools.ShockwaveParticlePool.RequestParticle();
            p.SetTypeInfo(position, lifetime, maxScale);
            GlobalParticleSystem.AddParticleToSystem(p, Layering.DrawLayer.AfterPlayers);
        }

        public override void Update(ref ParticleRendererSettings settings)
        {
            Scale = Vector2.One * MaxScale * Time / (float)Lifetime;
            //ShockwaveRenderer.IsActive = true;
            base.Update(ref settings);
        }

        public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch)
        {
            
        }
    }

    public class ShockwaveParticleRenderer : ManualParticleHandler<ShockwaveParticle>
    {
        //public static RenderTarget2D RenderTarget;
        //public override void Load()
        //{
        //    if (!Main.dedServ)
        //    {
        //        var gd = Main.graphics.GraphicsDevice;
        //        Main.QueueMainThreadAction(() =>
        //        {
        //            RenderTarget = new RenderTarget2D(gd, (int)gd.Viewport.Width, (int)gd.Viewport.Height);
        //            Main.OnPreDraw += PrepareRenderTarget;
        //        });
        //    }
        //}

        //public override void Unload()
        //{
        //    if (!Main.dedServ)
        //    {
        //        Main.QueueMainThreadAction(() =>
        //        {
        //            RenderTarget.Dispose();
        //            Main.OnPreDraw -= PrepareRenderTarget;
        //        });
        //    }
        //}

        public override void DrawParticles(SpriteBatch spriteBatch, DrawLayer layer, ref ParticleRendererSettings settings)
        {
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            if (_particlesByDrawLayer.ContainsKey(layer))
            {
                foreach (ShockwaveParticle particle in _particlesByDrawLayer[layer])
                {
                    DrawParticle(particle, spriteBatch);
                }
            }
            spriteBatch.End();
        }
        private void DrawParticle(ShockwaveParticle particle, SpriteBatch spriteBatch)
        {
            var texture = Core.AssetReferences.Common.Graphics.Particles.ParticleTextures.ShockwaveParticle.Asset.Value;
            Vector2 origin = texture.Size() * 0.5f;
            spriteBatch.Draw(texture, particle.Position - Main.screenPosition, null, Color.White * 10 * particle.Opacity, 0, origin, particle.Scale, SpriteEffects.None, 0);
        }

        //private void PrepareRenderTarget(Microsoft.Xna.Framework.GameTime obj)
        //{
        //    if (!ShockwaveRenderer.IsActive)
        //        return;

        //    var spriteBatch = Main.spriteBatch;
        //    var graphicDevice = Main.instance.GraphicsDevice;

        //    graphicDevice.SetRenderTarget(RenderTarget);
        //    graphicDevice.Clear(Color.Transparent);

        //    spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.ZoomMatrix);

        //    foreach (List<IParticle> particleList in _particlesByDrawLayer.Values)
        //    {
        //        foreach (ShockwaveParticle particle in particleList)
        //        {
        //            Texture2D texture = Core.AssetReferences.Common.Graphics.Particles.ParticleTextures.ShockwaveParticle.Asset.Value;
        //            spriteBatch.Draw(texture, particle.Position - Main.screenPosition, null, Color.White, 0, texture.Size() * 0.5f, particle.Scale, SpriteEffects.None, 0);
        //        }
        //    }

        //    spriteBatch.End();
        //}
    }
}
