
using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Metaballs
{
    public class GolemFlameMetaball : Metaball
    {
        public override IEnumerable<Texture2D> LayerTextures => [FargoSoulsUtil.EModeRespritesActive? FargoTexture.Metaballs.LightBluePixel.Asset.Value : FargoTexture.Metaballs.FlamePixel.Asset.Value];

        public override Color EdgeColor(int drawLayer) => Color.Transparent;

        public override bool ShouldRender => GolemFlameMetaballParticle.FlameMetaball.Count >= 1;

        public override DrawLayer[] DrawLayers => [DrawLayer.BeforeTiles_Solid, DrawLayer.BeforeNPCs];

        public override bool FixedToScreen => false;

        internal override void Update()
        {
            foreach (var p in GolemFlameMetaballParticle.FlameMetaball)
                p.Update();

            GolemFlameMetaballParticle.FlameMetaball.RemoveAll(p => p.Size <= 0.05f);
        }

        internal override void PreDrawCallContent()
        {
            foreach (var p in GolemFlameMetaballParticle.FlameMetaball)
            {
                p.Draw();
            }
        }
        internal override void ClearInstances()
        {   

            GolemFlameMetaballParticle.FlameMetaball.Clear();
        }
        
        /*
        public override bool PerformCustomSpritebatchBegin(SpriteBatch spriteBatch)
        {
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.Default, RasterizerState.CullNone, null, Matrix.Identity);
            return true;
        }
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
        */
        
    }

    public class GolemFlameMetaballParticle
    {
        internal static List<GolemFlameMetaballParticle> FlameMetaball { get; private set; } = [];

        public Vector2 Center;
        public Vector2 Velocity;
        public float Size;

        private GolemFlameMetaballParticle(Vector2 center, Vector2 velocity, float size)
        {
            Center = center;
            Velocity = velocity;
            Size = size;
        }

        public static void SpawnParticle(Vector2 center, Vector2 velocity, float size)
        {
            FlameMetaball.Add(new(center, velocity, size));
        }

        public void Update()
        {
            Center += Velocity;
            Size *= 0.95f;
        }

        public void Draw()
        {
            Texture2D baseTex = FargoTexture.Metaballs.BasicCircle.Asset.Value;

            ModContent.GetInstance<GolemFlameMetaball>().AddMetaballFill(new(baseTex, Center - Main.screenPosition, null, 0f, baseTex.Size() / 2f, Size, SpriteEffects.None), 1);
        }
    }
}
