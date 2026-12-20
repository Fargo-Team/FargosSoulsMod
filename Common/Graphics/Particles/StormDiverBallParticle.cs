using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class StormDiverBallParticle : BaseParticle
    {
        private static Asset<Texture2D> Texture => Core.AssetReferences.Common.Graphics.Particles.ParticleTextures.Bloom.Asset;

        public Vector2 BaseScale;
        public float FlickerFactor;
        public float FlickerSpeed;

        public Color BloomColor;
        public bool UseBloom;

        public Entity AttachedEntity;
        public Vector2 Offset;


        /// <summary>
        /// The scale for a texture of size 100x100px.
        /// </summary>
        public virtual Vector2 DrawScale => Scale * 0.3f;
        public void SetTypeInfo(Vector2 position, Entity attachedEntity, Vector2 offset, Color drawColor, Vector2 startScale, float flickerFactor, float flickerSpeed, int lifetime, bool useExtraBloom = false, Color? extraBloomColor = null)
        {
            Position = position;
            Velocity = Vector2.Zero;

            AttachedEntity = attachedEntity;
            Offset = offset;

            DrawColor = drawColor;
            Scale = BaseScale = startScale;
            FlickerFactor = flickerFactor;
            FlickerSpeed = flickerSpeed;
            Lifetime = lifetime;
            UseBloom = useExtraBloom;
            extraBloomColor ??= Color.White;

            BloomColor = extraBloomColor.Value;

            ShouldDrawAdditively = true; // button that does nothing

        }
        public static void Spawn(Vector2 position, Entity attachedEntity, Vector2 offset, Color drawColor, Vector2 startScale, float flickerFactor, float flickerSpeed, int lifetime, bool useExtraBloom = false, Color? extraBloomColor = null)
        {
            StormDiverBallParticle p = GlobalParticlePools.StormDiverBallParticlePool.RequestParticle();
            p.SetTypeInfo(position, attachedEntity, offset, drawColor, startScale, flickerFactor, flickerSpeed, lifetime, useExtraBloom, extraBloomColor);
            GlobalParticleSystem.AddParticleToSystem(p, Layering.DrawLayer.AfterDusts, true);
        }
        public override void Update(ref ParticleRendererSettings settings)
        {
            base.Update(ref settings);

            Opacity = MathHelper.Lerp(0f, 1f, FargoSoulsUtil.SineInOut(Math.Min(1, LifetimeCompletionRatio * 3)));
            Scale = BaseScale * (1f + FlickerFactor * MathF.Sin(MathHelper.Pi * LifetimeCompletionRatio / FlickerSpeed));

            if (AttachedEntity != null && AttachedEntity.active)
            {
                Vector2 offset = Offset;
                offset.X *= AttachedEntity.direction;
                Position = AttachedEntity.Center + offset;
                Velocity = Vector2.Zero;
            }
            else
            {
                Kill();
            }
        }
        public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch)
        {
            SpriteEffects direction = Direction == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(Texture.Value, Position - Main.screenPosition, null, AdjustColorToAlphaZero(DrawColor) * 2f * Opacity, Rotation, Texture.Value.Size() / 2, DrawScale, direction, 0f);

            if (UseBloom)
                spriteBatch.Draw(Texture.Value, Position - Main.screenPosition, null, AdjustColorToAlphaZero(BloomColor) * 2f * Opacity, Rotation, Texture.Value.Size() / 2, DrawScale * 0.66f, direction, 0f);

        }
    }
}
