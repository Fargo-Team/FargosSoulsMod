using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Metaballs
{
    public class SkeletronMetaball : MetaballType
    {
        public override string MetaballAtlasTextureToUse => "FargowiltasSouls.MetaballBase";

        public override bool ShouldRender => ActiveParticleCount >= 1;

        public virtual bool HellZone => false;
        public bool Recolor => SoulConfig.Instance.BossRecolors && WorldSavingSystem.EternityMode && !HellZone;

        public override Color EdgeColor => Recolor ? Color.DarkRed : Color.MidnightBlue;

        public override Func<Texture2D>[] LayerTextures =>
        [
        () => Recolor ? ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/Metaballs/CoffinSoulPixel").Value : ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/Metaballs/LightBluePixel").Value
        ];

        public override bool LayerIsFixedToScreen(int layerIndex) => true;

        public override bool ShouldKillParticle(MetaballInstance particle) => particle.Size <= 6f;
        public override bool DrawnManually => true;
        public override void Load()
        {
            On_Main.DrawNPCs += DrawMetaballs;
            base.Load();
        }

        private void DrawMetaballs(On_Main.orig_DrawNPCs orig, Main self, bool behindTiles)
        {
            var metaball = HellZone ? ModContent.GetInstance<HellZoneMetaball>() : ModContent.GetInstance<SkeletronMetaball>();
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
            particle.Velocity *= 0.99f;
            particle.Velocity.Y -= 0.25f;
            particle.Size *= 0.89f;
        }
    }

    public class HellZoneMetaball : SkeletronMetaball
    {
        public override bool HellZone => true;
    }
}
