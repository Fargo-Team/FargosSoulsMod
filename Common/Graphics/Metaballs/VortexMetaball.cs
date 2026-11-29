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
    public class VortexMetaball : MetaballType
    {
        public override string MetaballAtlasTextureToUse => "FargowiltasSouls.MetaballBase";

        public override bool ShouldRender => ActiveParticleCount >= 1;

        public override Color EdgeColor => Color.Lerp(Color.Cyan, Color.Lime, 0.25f);

        public override Func<Texture2D>[] LayerTextures =>
        [
        () => ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/Metaballs/CosmosMetaballLayer").Value
        ];

        public override bool LayerIsFixedToScreen(int layerIndex) => true;

        public override bool ShouldKillParticle(MetaballInstance particle) => particle.Size <= 0f;
        public override bool DrawnManually => true;
        public override void Load()
        {
            On_Main.DrawNPCs += DrawMetaballs;
            base.Load();
        }

        private void DrawMetaballs(On_Main.orig_DrawNPCs orig, Main self, bool behindTiles)
        {
            var metaball = ModContent.GetInstance<VortexMetaball>();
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
            particle.Velocity *= 0.96f;
            particle.Size *= 0.9f;
        }
    }
}
