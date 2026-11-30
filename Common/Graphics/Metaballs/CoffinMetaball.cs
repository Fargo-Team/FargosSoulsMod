using FargowiltasSouls.Common.Graphics.Layering;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Graphics.Renderers;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Metaballs
{
    public class CoffinMetaball : Metaball
    {
        public override IEnumerable<Texture2D> LayerTextures => [FargoTexture.Metaballs.CoffinSoulPixel.Asset.Value];

        public override bool ShouldRender => CoffinMetaballParticle.CoffinMetaball.Count >= 1;

        internal override void Update()
        {
            foreach (var p in CoffinMetaballParticle.CoffinMetaball)
                p.Update();

            CoffinMetaballParticle.CoffinMetaball.RemoveAll(p => p.Size <= 0.01f);
        }

        internal override void PreDrawCallContent()
        {
            foreach (var p in CoffinMetaballParticle.CoffinMetaball)
                p.Draw();
        }

        internal override void ClearInstances()
        {
            CoffinMetaballParticle.CoffinMetaball.Clear();
        }

        public override bool FixedToScreen => true;
        public override Color EdgeColor(int drawLayer) => Color.Lerp(Color.MediumPurple, Color.White, 0.5f);

        public override DrawLayer[] DrawLayers => [DrawLayer.BeforeTiles_Solid, DrawLayer.BeforeNPCs];

    }

    public class CoffinMetaballParticle
    {
        internal static List<CoffinMetaballParticle> CoffinMetaball { get; private set; } = [];

        public float Size;
        public Vector2 Velocity;
        public Vector2 Center;

        //public DrawLayer Layer;

        private CoffinMetaballParticle(Vector2 center, Vector2 velocity, float size/*, DrawLayer drawLayer*/)
        {
            Size = size;
            Velocity = velocity;
            Center = center;
            //Layer = drawLayer;
        }

        public void Update()
        {
            Size *= 0.92f;
            Velocity *= 0.99f;
            Center += Velocity;
        }

        public static void SpawnParticle(Vector2 center, Vector2 velocity, float size)
        {
            CoffinMetaball.Add(new(center, velocity, size/*, layer*/));
        }

        public void Draw()
        {
            Texture2D circle = FargoTexture.Metaballs.BasicCircle.Asset.Value;
            ModContent.GetInstance<CoffinMetaball>().AddMetaballFill(new(circle, Center - Main.screenPosition, null, 0f, circle.Size() / 2f, Size, SpriteEffects.None), 1);
        }
    }
}
