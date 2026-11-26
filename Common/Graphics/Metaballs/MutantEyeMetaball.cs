using FargowiltasSouls.Common.Graphics.Layering;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Graphics.Renderers;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Metaballs
{
    public class MutantEyeMetaball : Metaball
    {
        public override IEnumerable<Texture2D> LayerTextures => [FargoTexture.Metaballs.CosmosMetaballLayer.Asset.Value];

        public override bool ShouldRender => true;

        public override Color EdgeColor(int drawLayer) => Color.DodgerBlue;

        public override DrawLayer[] DrawLayers => [DrawLayer.BeforeNPCs, DrawLayer.AfterNPCs];

        public override bool FixedToScreen => true;

        internal override void Update()
        {
            foreach (var p in MutantEyeMetaballParticle.MutantEyeMetaball)
                p.Update();

            MutantEyeMetaballParticle.MutantEyeMetaball.RemoveAll(p => p.Size <= 0.01f);
        }

        internal override void PreDrawCallContent()
        {
            foreach (var p in MutantEyeMetaballParticle.MutantEyeMetaball)
                p.Draw();
        }

        internal override void ClearInstances()
        {
            MutantEyeMetaballParticle.MutantEyeMetaball.Clear();
        }

    }

    public class MutantEyeMetaballParticle
    {
        internal static List<MutantEyeMetaballParticle> MutantEyeMetaball { get; private set; } = [];

        public float Size;
        public Vector2 Velocity;
        public Vector2 Center;

        public float SizeToGrow;

        private MutantEyeMetaballParticle(Vector2 center, Vector2 velocity, float size, float sizeToGrow)
        {
            Size = size;
            Velocity = velocity;
            Center = center;
            SizeToGrow = sizeToGrow;
        }

        public void Update()
        {
            Center += Velocity;
            if (Size < SizeToGrow)
            {
                Size *= 1.5f;
                Velocity += Main.rand.NextVector2Circular(0.3f, 0.3f);
            }
            else
            {
                SizeToGrow = 0;
                Size *= 0.9f;
                Velocity *= 0.9f;
            }
        }

        public static void SpawnParticle(Vector2 center, Vector2 velocity, float size, float sizeToGrow)
        {
            MutantEyeMetaball.Add(new(center, velocity, size, sizeToGrow));
        }

        public void Draw()
        {
            Texture2D baseTex = FargoTexture.Metaballs.BasicCircle.Asset.Value;

            ModContent.GetInstance<MutantEyeMetaball>().AddMetaballFill(new(baseTex, Center - Main.screenPosition, null, 0f, baseTex.Size() / 2f, Size, SpriteEffects.None), 1);
        }
    }
}
