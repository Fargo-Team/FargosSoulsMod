using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Metaballs
{
    public class MutantEyeMetaball : MetaballType
    {
        public override string MetaballAtlasTextureToUse => "FargowiltasSouls.MetaballBase";

        public override bool ShouldRender => ActiveParticleCount >= 1;

        public override Color EdgeColor => Color.DodgerBlue;

        public override Func<Texture2D>[] LayerTextures =>
        [
        () => ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/Metaballs/CosmosMetaballLayer").Value
        ];

        public override bool LayerIsFixedToScreen(int layerIndex) => true;

        public override bool ShouldKillParticle(MetaballInstance particle) => particle.Size <= 7f && particle.ExtraInfo[0] == 0;
        public override bool DrawnManually => true;
        public override void Load()
        {
            On_Main.DrawNPCs += DrawMetaballs;
            base.Load();
        }

        private static void DrawMetaballs(On_Main.orig_DrawNPCs orig, Main self, bool behindTiles)
        {
            var metaball = ModContent.GetInstance<MutantEyeMetaball>();
            if (metaball.ShouldRender)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointWrap, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                metaball.RenderLayerWithShader();
                Main.spriteBatch.ResetToDefault();
            }

            orig(self, behindTiles);
        }
        public override void UpdateParticle(MetaballInstance particle)
        {
            ref float sizeToGrow = ref particle.ExtraInfo[0];
            if (particle.Size < sizeToGrow)
            {
                particle.Size *= 1.5f;
                particle.Velocity += Main.rand.NextVector2Circular(0.3f, 0.3f);
            }
            else
            {
                sizeToGrow = 0;
                particle.Size *= 0.9f;
                particle.Velocity *= 0.9f;
            }
        }
    }
}
