using FargowiltasSouls.Common.Graphics.Layering;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;


namespace FargowiltasSouls.Common.Graphics.Metaballs
{
    public class VortexMetaball : Metaball
    {
        public override IEnumerable<Texture2D> LayerTextures => [FargoTexture.Metaballs.CosmosMetaballLayer.Asset.Value];

        public override bool ShouldRender => VortexMetaballParticle.VortexMetaball.Count >= 1;

        public override Color EdgeColor(int drawLayer) => Color.Lerp(Color.Cyan, Color.Lime, 0.25f);
        public override bool FixedToScreen => true;
        public override DrawLayer[] DrawLayers => [DrawLayer.AfterNPCs, DrawLayer.AfterDusts];

        internal override void Update()
        {
            foreach (var p in VortexMetaballParticle.VortexMetaball)
                p.Update();

            VortexMetaballParticle.VortexMetaball.RemoveAll(p => p.Size <= 0.05f);
        }

        internal override void PreDrawCallContent()
        {
            foreach (var p in VortexMetaballParticle.VortexMetaball)
                p.Draw();
        }

        internal override void ClearInstances()
        {
            VortexMetaballParticle.VortexMetaball.Clear();
        }
    }

    public class VortexMetaballParticle
    {
        internal static List<VortexMetaballParticle> VortexMetaball { get; private set; } = [];

        public float Size;
        public Vector2 Velocity;
        public Vector2 Center;

        private VortexMetaballParticle(Vector2 center, Vector2 velocity, float size)
        {
            Size = size;
            Velocity = velocity;
            Center = center;
        }

        public void Update()
        {
            Velocity *= 0.96f;
            Size *= 0.9f;
            Center += Velocity;
        }

        public static void SpawnParticle(Vector2 center, Vector2 velocity, float size)
        {
            VortexMetaball.Add(new(center, velocity, size));
        }

        public void Draw()
        {
            Texture2D baseTex = FargoTexture.Metaballs.BasicCircle.Asset.Value;

            ModContent.GetInstance<VortexMetaball>().AddMetaballFill(new(baseTex, Center - Main.screenPosition, null, 0f, baseTex.Size() / 2f, Size, SpriteEffects.None), 1);
        }
    }
}
