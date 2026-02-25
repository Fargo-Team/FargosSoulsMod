using System;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Metaballs
{
    public class CosmosMetaball : MetaballType
    {
        public override string MetaballAtlasTextureToUse => "FargowiltasSouls.CosmosMetaball";

        public override bool ShouldRender => ActiveParticleCount >= 1;

        public override Color EdgeColor => Color.Lerp(Color.MediumPurple, Color.DarkBlue, 0.6f);

        public override Func<Texture2D>[] LayerTextures =>
        [
        () => ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/Metaballs/CosmosMetaballLayer").Value
        ];

        public override bool LayerIsFixedToScreen(int layerIndex) => false;

        public override bool ShouldKillParticle(MetaballInstance particle) => particle.Size <= 7f && particle.ExtraInfo[0] == 0; 
        public override bool DrawnManually => true;
        public override void Load()
        {
            On_Main.DrawNPCs += DrawMetaballs;
            base.Load();
        }

        private static void DrawMetaballs(On_Main.orig_DrawNPCs orig, Main self, bool behindTiles)
        {
            var metaball = ModContent.GetInstance<CosmosMetaball>();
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
            particle.Velocity.X *= 0.99f;
            if (particle.Size < sizeToGrow)
            {
                if (particle.Velocity.Y < particle.ExtraInfo[1] * 3)
                    particle.Velocity.Y += particle.ExtraInfo[1];
                particle.Size *= 1.1f;
            }
            else
            {
                sizeToGrow = 0;
                particle.Size *= 0.9f;
                particle.Velocity.Y *= 0.9f;
            }
        }
    }
}
