 
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Metaballs
{
    public class FlameMetaball : MetaballType
    {
        public override string MetaballAtlasTextureToUse => "FargowiltasSouls.AlphaBloom";

        public override bool ShouldRender => ActiveParticleCount >= 1;

        public override Color EdgeColor => Color.Transparent;

        public override Func<Texture2D>[] LayerTextures => [() => ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/Metaballs/FlamePixel").Value];

        public override bool LayerIsFixedToScreen(int layerIndex) => false;

        public override bool ShouldKillParticle(MetaballInstance particle) => particle.Size <= 2f;

        public override void UpdateParticle(MetaballInstance particle)
        {
            particle.Size *= 0.95f;
        }

        public override bool PerformCustomSpritebatchBegin(SpriteBatch spriteBatch)
        {
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.Default, RasterizerState.CullNone, null, Matrix.Identity);
            return true;
        }
        private static Core.WrapperShaderData<ShaderEffect.FlameMetaballShader.Parameters> Shader;
        public override void PrepareShaderForTarget(int layerIndex)
        {
            bool recolor = SoulConfig.Instance.BossRecolors && WorldSavingSystem.EternityMode;
            Shader ??= ShaderEffect.FlameMetaballShader.CreateAutoloadPass();
            var texture = FargoTexture.Noise.HarshNoise.Asset;
            Main.graphics.GraphicsDevice.Textures[1] = texture.Value;

            Shader.Parameters.mainColor = (recolor ? Color.Lerp(Color.Cyan, Color.LightSkyBlue, 0.5f) : Color.OrangeRed).ToVector4();

            Vector2 screenSize = Main.ScreenSize.ToVector2();
            Vector2 parallaxOffset = Main.screenPosition / screenSize;
            Shader.Parameters.parallax =  parallaxOffset;
            Shader.Parameters.screenSize = screenSize;
            Shader.Parameters.layerSize = texture.Value.Size();

            Shader.Apply();
        }
    }
}
