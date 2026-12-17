using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class FeatherParticle : BaseParticle
    {
        private static Asset<Texture2D> Texture => Core.AssetReferences.Common.Graphics.Particles.ParticleTextures.FeatherParticle.Asset;
        public Color BloomColor;
        public bool UseBloom;

        public static void Spawn(Vector2 worldPosition, Vector2 velocity, Color drawColor, float scale, int lifetime, bool useBloom = false, Color? bloomColor = null)
        {
            FeatherParticle p = GlobalParticlePools.FeatherParticlePool.RequestParticle();
            p.Position = worldPosition;
            p.Velocity = velocity;
            p.DrawColor = drawColor;
            p.Scale = new(scale);
            p.Lifetime = lifetime;
            p.UseBloom = useBloom;
            bloomColor ??= Color.White;
            p.BloomColor = bloomColor.Value;
            p.Rotation = p.Velocity.ToRotation() + MathHelper.PiOver2 + Main.rand.NextFloat(0, 3.14f);
            GlobalParticleSystem.AddParticleToSystem(p, Layering.DrawLayer.AfterDusts, true);
        }
        static int StartShrinkTime = 20;
        static int StartSlowTime = 30;
        public override void Update(ref ParticleRendererSettings settings)
        {
            base.Update(ref settings);

            if (Time > StartSlowTime)
            {
                Velocity.X *= 0.96f;
                if (Velocity.Y < 2) Velocity.Y += 0.2f;
                if (Velocity.Y > 2) Velocity.Y *= 0.96f;
            }
            if (Time > Lifetime - StartShrinkTime)
            {
                Scale *= 0.96f;
                //DrawColor *= 0.9f;
                BloomColor *= 0.96f;
            }
            Rotation += MathHelper.ToRadians(Velocity.Length() / 3);
        }
        public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch)
        {
            //Vector2 scale = new Vector2(0.5f, 1.6f) * Scale;
            Color color = Lighting.GetColor(Position.ToTileCoordinates(), DrawColor);
            spriteBatch.Draw(Texture.Value, Position - Main.screenPosition, null, color * Opacity, Rotation, Texture.Value.Size() / 2, Scale, SpriteEffects.None, 0);
            spriteBatch.Draw(Texture.Value, Position - Main.screenPosition, null, color * Opacity, Rotation, Texture.Value.Size() / 2, Scale * new Vector2(0.45f, 1f), SpriteEffects.None, 0);

            if (UseBloom)
                spriteBatch.Draw(Texture.Value, Position - Main.screenPosition, null, BloomColor * 0.5f * Opacity, Rotation, Texture.Value.Size() / 2, Scale, SpriteEffects.None, 0);
        }
    }
}
