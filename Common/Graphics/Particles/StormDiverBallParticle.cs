using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class StormDiverBallParticle : Particle
    {
        public override string AtlasTextureName => "FargowiltasSouls.Bloom";

        public override BlendState BlendState => BlendState.Additive;

        public readonly Vector2 BaseScale;
        public float FlickerFactor;
        public float FlickerSpeed;

        public Color BloomColor;

        public readonly bool UseBloom;

        public Entity AttachedEntity;
        public Vector2 Offset;


        /// <summary>
        /// The scale for a texture of size 100x100px.
        /// </summary>
        public virtual Vector2 DrawScale => Scale * 0.3f;

        public StormDiverBallParticle(Vector2 position, Entity attachedEntity, Vector2 offset, Color drawColor, Vector2 startScale, float flickerFactor, float flickerSpeed, int lifetime, bool useExtraBloom = false, Color? extraBloomColor = null)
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
        }

        public sealed override void Update()
        {
            Opacity = MathHelper.Lerp(0f, 1f, FargoSoulsUtil.SineInOut(Math.Min(1, LifetimeRatio * 3)));
            Scale = BaseScale * (1f + FlickerFactor * MathF.Sin(MathHelper.Pi * LifetimeRatio / FlickerSpeed));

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

        public sealed override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(Texture, Position - Main.screenPosition, Frame, DrawColor * 2f * Opacity, Rotation, null, DrawScale, Direction.ToSpriteDirection());

            if (UseBloom)
                spriteBatch.Draw(Texture, Position - Main.screenPosition, null, BloomColor * 2f * Opacity, Rotation, null, DrawScale * 0.66f, Direction.ToSpriteDirection());
        }
    }
}
