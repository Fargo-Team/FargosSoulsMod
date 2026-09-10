using FargowiltasSouls.Assets.Textures;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class LightningBoltParticle : Particle
    {
        public override string AtlasTextureName => "FargowiltasSouls.LightningBoltParticle";
        public override BlendState BlendState => BlendState.Additive;
        public override int FrameCount => 4;

        public LightningBoltParticle(Vector2 position, Vector2 velocity, Color color, int lifeTime, Vector2 scale, float rotation = 0)
        {
            Position = position;
            Velocity = velocity;
            DrawColor = color;
            Lifetime = lifeTime;
            Scale = scale;
            Opacity = 1;
            Rotation = rotation;

            const int frameLength = 125;
            Frame = new(0, Main.rand.Next(FrameCount) * frameLength, frameLength, frameLength);
            Rotation = Main.rand.NextFloat(MathHelper.TwoPi);
        }

        public override void Update()
        {
            //if (Time >= Lifetime - 10)
            //    Opacity *= 0.965f;

            Opacity = MathF.Sin(Time * MathHelper.Pi / Lifetime);
            Scale = new Vector2(1.5f, 0.25f) * 2f;
            DrawColor *= 1.025f;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            var bloom = FargoAssets.BloomParticleTexture.Value;
            Vector2 origin = bloom.Size() / 2;

            spriteBatch.Draw(bloom, Position - Main.screenPosition, null, DrawColor * Opacity * 0.65f, Rotation, origin, Scale * 2.5f, SpriteEffects.None, 0);

            //var shader = ShaderManager.GetShader("FargowiltasSouls.LightningBoltParticleShader");
            //shader.SetTexture(FargoAssets.CrustyNoise, 1);
            //shader.TrySetParameter("globalTime", Main.GlobalTimeWrappedHourly);
            //shader.TrySetParameter("mainColor", DrawColor.ToVector4());

            base.Draw(spriteBatch);
        }
    }
}
