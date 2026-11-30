using System.Collections.Generic;
using FargowiltasSouls.Common.Graphics.Layering;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Metaballs
{
    public class SpiritMetaball : Metaball
    {
        public override IEnumerable<Texture2D> LayerTextures => [FargoTexture.Metaballs.VeryBlackButNotEntirelyPixel.Asset.Value];

        public override bool ShouldRender => SpiritMetaballParticle.SpiritMetaball.Count >= 1;

        internal override void Update()
        {
            foreach (var p in SpiritMetaballParticle.SpiritMetaball)
                p.Update();

            SpiritMetaballParticle.SpiritMetaball.RemoveAll(p => p.Size <= 0.01f);
        }

        internal override void PreDrawCallContent()
        {
            foreach (var p in SpiritMetaballParticle.SpiritMetaball)
                p.Draw();
        }

        internal override void ClearInstances()
        {
            SpiritMetaballParticle.SpiritMetaball.Clear();
        }

        public override bool FixedToScreen => true;
        public override Color EdgeColor(int drawLayer) => Color.Black;

        public override DrawLayer[] DrawLayers => [DrawLayer.BeforeTiles_Solid, DrawLayer.BeforeNPCs];

    }

    public class SpiritMetaballParticle
    {
        internal static List<SpiritMetaballParticle> SpiritMetaball { get; private set; } = [];

        public float Size;
        public Vector2 Velocity;
        public Vector2 Center;

        //public DrawLayer Layer;

        private SpiritMetaballParticle(Vector2 center, Vector2 velocity, float size/*, DrawLayer drawLayer*/)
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
            SpiritMetaball.Add(new(center, velocity, size));
        }

        public void Draw()
        {
            Texture2D circle = FargoTexture.Metaballs.BasicCircle.Asset.Value;
            ModContent.GetInstance<SpiritMetaball>().AddMetaballFill(new(circle, Center - Main.screenPosition, null, 0f, circle.Size() / 2f, Size, SpriteEffects.None), 1);
        }
    }
}
