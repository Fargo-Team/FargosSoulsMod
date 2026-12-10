using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using JetBrains.Annotations;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Graphics.Renderers;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Metaballs
{
    public class PlanteraMetaball : Metaball
    {
        public override IEnumerable<Texture2D> LayerTextures => [FargoSoulsUtil.EModeRespritesActive? FargoTexture.Metaballs.LightBluePixel.Asset.Value : FargoTexture.Metaballs.LimeGreenPixel.Asset.Value];

        public override Color EdgeColor(int drawLayer) => (FargoSoulsUtil.EModeRespritesActive ? Color.DeepSkyBlue : Color.LimeGreen) * 0.6f;

        public override bool ShouldRender => PlanteraMetaballParticle.PlanteraMetaball.Count >= 1;

        public override bool FixedToScreen => true;

        public override DrawLayer[] DrawLayers => [DrawLayer.BeforeNPCs, DrawLayer.AfterNPCs];

        public override Color DrawLayerColor(int layer) => Color.White * 0.33f;


        internal override void Update()
        {
            foreach (var p in PlanteraMetaballParticle.PlanteraMetaball)
                p.Update();

            PlanteraMetaballParticle.PlanteraMetaball.RemoveAll(p => p.Size <= 0.05f);
        }

        internal override void PreDrawCallContent()
        {
            foreach (var p in PlanteraMetaballParticle.PlanteraMetaball)
                p.Draw();
        }

        internal override void ClearInstances()
        {
            PlanteraMetaballParticle.PlanteraMetaball.Clear();
        }

    }

    public class PlanteraMetaballPink : PlanteraMetaball
    {
        public override Color EdgeColor(int drawLayer) => Color.HotPink * 0.6f;

        public override IEnumerable<Texture2D> LayerTextures => [FargoTexture.Metaballs.DarkPinkPixel.Asset.Value];
    }

    public class PlanteraMetaballParticle
    {
        internal static List<PlanteraMetaballParticle> PlanteraMetaball { get; private set; } = [];
        public float Size;
        public Vector2 Velocity;
        public Vector2 Center;

        public bool BePink;

        private PlanteraMetaballParticle(Vector2 center, Vector2 velocity, float size, bool pink = false)
        {
            Center = center;
            Velocity = velocity;
            Size = size;
            BePink = pink;
        }

        public void Update()
        {
            Center += Velocity;
            Velocity *= 0.99f;
            Size *= 0.955f;
        }

        public static void SpawnParticle(Vector2 center, Vector2 velocity, float size, bool pink = false)
        {
            PlanteraMetaball.Add(new(center, velocity, size, pink));
        }

        public void Draw()
        {
            Texture2D baseTex = FargoTexture.Metaballs.BasicCircle.Asset.Value;
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointWrap, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            if (BePink)
                ModContent.GetInstance<PlanteraMetaballPink>().AddMetaballFill(new(baseTex, Center - Main.screenPosition, null, 0f, baseTex.Size() / 2f, Size, SpriteEffects.None), 1);
            else
                ModContent.GetInstance<PlanteraMetaball>().AddMetaballFill(new(baseTex, Center - Main.screenPosition, null, 0f, baseTex.Size() / 2f, Size, SpriteEffects.None), 1);
            Main.spriteBatch.End();
        }
    }
}
