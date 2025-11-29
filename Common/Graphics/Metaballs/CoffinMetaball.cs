using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Metaballs
{
    public class CoffinMetaball : MetaballType
    {
        public override string MetaballAtlasTextureToUse => "FargowiltasSouls.MetaballBase";

        public override bool ShouldRender => ActiveParticleCount >= 1;

        public override Color EdgeColor => Color.Lerp(Color.MediumPurple, Color.White, 0.5f);

        public override Func<Texture2D>[] LayerTextures =>
        [
        () => ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/Metaballs/CoffinSoulPixel").Value
        ];

        public override bool LayerIsFixedToScreen(int layerIndex) => true;

        public override bool ShouldKillParticle(MetaballInstance particle) => particle.Size <= 4f;
        public override bool DrawnManually => true;
        public override void Load()
        {
            On_Main.DrawNPCs += DrawMetaballs;
            base.Load();
        }

        private static void DrawMetaballs(On_Main.orig_DrawNPCs orig, Main self, bool behindTiles)
        {
            var metaball = ModContent.GetInstance<CoffinMetaball>();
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
            ref float timer = ref particle.ExtraInfo[0];
            if (++timer > 2)
                particle.Size *= 0.92f;
            particle.Velocity *= 0.99f;
            particle.Velocity.Y += particle.ExtraInfo[1];
        }
    }

    public class CoffinMetaballAfterNPC : MetaballType
    {
        public override string MetaballAtlasTextureToUse => "FargowiltasSouls.MetaballBase";

        public override bool ShouldRender => ActiveParticleCount >= 1;

        public override Color EdgeColor => Color.Lerp(Color.MediumPurple, Color.White, 0.5f);

        public override Func<Texture2D>[] LayerTextures =>
        [
        () => ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/Metaballs/CoffinSoulPixel").Value
        ];

        public override bool LayerIsFixedToScreen(int layerIndex) => true;

        public override bool ShouldKillParticle(MetaballInstance particle) => particle.Size <= 4f;
        public override bool DrawnManually => false;
        /*
        public override void Load()
        {
            On_Main.DrawNPCs += DrawMetaballs;
            base.Load();
        }

        private static void DrawMetaballs(On_Main.orig_DrawNPCs orig, Main self, bool behindTiles)
        {
            var metaball = ModContent.GetInstance<CoffinMetaballAfterNPC>();
            if (metaball.ShouldRender)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointWrap, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                metaball.RenderLayerWithShader();
                Main.spriteBatch.ResetToDefault();
            }

            orig(self, behindTiles);
        }
        */
        public override void UpdateParticle(MetaballInstance particle)
        {
            ref float timer = ref particle.ExtraInfo[0];
            if (++timer > 2)
                particle.Size *= 0.92f;
            particle.Velocity *= 0.99f;
            particle.Velocity.Y += particle.ExtraInfo[1];
        }
    }
}
