using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.Graphics.Shaders;
using Terraria.ID;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class HexagonParticle : Particle
	{
        public override string AtlasTextureName => "FargowiltasSouls.HexagonParticle";
        public Color BloomColor;
        public readonly bool UseBloom;

        public override BlendState BlendState => BlendState.AlphaBlend;

        public HexagonParticle(Vector2 worldPosition, Vector2 velocity, Color drawColor, float scale, int lifetime, bool useBloom = true, Color? bloomColor = null)
        {
            Position = worldPosition;
            Velocity = velocity;
            DrawColor = drawColor;
            Scale = new(scale);
            Lifetime = lifetime;
            UseBloom = useBloom;
            bloomColor ??= Color.White;
            BloomColor = bloomColor.Value;
        }

        public override void Update()
        {
            Velocity *= 0.95f;
            Scale *= 0.95f;
            Opacity = FargoSoulsUtil.SineInOut(1f - LifetimeRatio) ;
            Rotation += Velocity.X * 0.2f;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.UseBlendState(BlendState.Additive);

            spriteBatch.Draw(Texture, Position - Main.screenPosition, null, DrawColor * Opacity, Rotation, null, Scale);
            if (UseBloom)
                spriteBatch.Draw(Texture, Position - Main.screenPosition, null, BloomColor * 0.5f * Opacity, Rotation, null, Scale);

            spriteBatch.ResetToDefault();
        }
    }
}
