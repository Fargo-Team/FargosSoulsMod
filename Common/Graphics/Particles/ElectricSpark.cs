using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class ElectricSpark : BaseParticle
    {
        private static Asset<Texture2D> Texture => Core.AssetReferences.Common.Graphics.Particles.ParticleTextures.ElectricSpark.Asset;
        public static int FadeTime => 15;
        public bool UseBloom;
        public Color BloomColor;
        public static void Spawn(Vector2 worldPosition, Vector2 velocity, Color drawColor, float scale, int lifetime, bool useBloom = true, Color? bloomColor = null, DrawLayer drawLayer = DrawLayer.AfterDusts)
        {
            ElectricSpark p = GlobalParticlePools.ElectricSparkPool.RequestParticle();
            p.Position = worldPosition;
            p.Velocity = velocity;
            p.DrawColor = drawColor;
            p.Scale = new(scale);
            p.Lifetime = lifetime;
            p.UseBloom = useBloom;
            bloomColor ??= Color.White;
            p.BloomColor = bloomColor.Value;
            GlobalParticleSystem.AddParticleToSystem(p, drawLayer, true);
        }
        public override void Update(ref ParticleRendererSettings settings)
        {
            base.Update(ref settings);

            Velocity *= 0.95f;
            Scale *= 0.95f;
            Opacity = FargoSoulsUtil.SineInOut(1f - LifetimeCompletionRatio);
        }
        public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch)
        {
            Rotation = Velocity.ToRotation() + MathHelper.PiOver2;
            var lightningTexture = Texture.Value;
            int lightningFrames = 5;

            Rectangle GetRandomLightningFrame()
            {
                int frameHeight = lightningTexture.Height / lightningFrames;
                int frame = Main.rand.Next(lightningFrames);
                return new(0, frameHeight * frame, lightningTexture.Width, frameHeight);
            }

            var Frame = GetRandomLightningFrame();
            spriteBatch.Draw(lightningTexture, Position - Main.screenPosition, Frame, AdjustColorToAlphaZero(DrawColor) * Opacity, Rotation, Frame.Size() / 2, Scale, SpriteEffects.None, 0f);
            spriteBatch.Draw(lightningTexture, Position - Main.screenPosition, Frame, AdjustColorToAlphaZero(DrawColor) * Opacity, Rotation, Frame.Size() / 2, Scale * new Vector2(0.45f, 1f), SpriteEffects.None, 0f);

            if (UseBloom)
                spriteBatch.Draw(lightningTexture, Position - Main.screenPosition, Frame, AdjustColorToAlphaZero(BloomColor) * 0.5f * Opacity, Rotation, Frame.Size() / 2, Scale, SpriteEffects.None, 0f);
        }
    }
}