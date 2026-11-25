using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Graphics.Renderers;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Metaballs
{
    public class SkeletronMetaball : Metaball
    {
        public override IEnumerable<Texture2D> LayerTextures => [FargoSoulsUtil.EModeRespritesActive? FargoTexture.Metaballs.CoffinSoulPixel.Asset.Value : FargoTexture.Metaballs.LightBluePixel.Asset.Value];

        public override Color EdgeColor(int drawLayer) => FargoSoulsUtil.EModeRespritesActive? Color.DarkRed : Color.MidnightBlue;

        public override bool ShouldRender => SkeletronMetaballParticle.SkeletronMetaball.Count >= 1;

        public override DrawLayer[] DrawLayers => [DrawLayer.BeforeTiles_Solid, DrawLayer.BeforeNPCs];

        public override bool FixedToScreen => true;

        internal override void Update()
        {
            foreach (var p in SkeletronMetaballParticle.SkeletronMetaball)
                p.Update();

            SkeletronMetaballParticle.SkeletronMetaball.RemoveAll(p => p.Size <= 0.01f);
        }

        internal override void PreDrawCallContent()
        {
            foreach (var p in SkeletronMetaballParticle.SkeletronMetaball)
                p.Draw();
        }

        internal override void ClearInstances()
        {
            SkeletronMetaballParticle.SkeletronMetaball.Clear();
        }
    }

    public class HellZoneMetaball : SkeletronMetaball
    {
        public override IEnumerable<Texture2D> LayerTextures => [FargoTexture.Metaballs.LightBluePixel.Asset.Value];

        public override Color EdgeColor(int drawLayer) => Color.MidnightBlue;
    }

    public class SkeletronMetaballParticle
    {
        internal static List<SkeletronMetaballParticle> SkeletronMetaball { get; private set; } = [];
        public float Size;
        public Vector2 Velocity;
        public Vector2 Center;

        public bool ForceBlueMode;

        private SkeletronMetaballParticle(Vector2 center, Vector2 velocity, float size, bool forceBlueMode = false)
        {
            Center = center;
            Velocity = velocity;
            Size = size;
            ForceBlueMode = forceBlueMode;
        }

        public static void SpawnParticle(Vector2 center, Vector2 velocity, float size, bool forceBlueMode = false)
        {
            SkeletronMetaball.Add(new(center, velocity, size, forceBlueMode));
        }

        public void Update()
        {
            Center += Velocity;
            Velocity *= 0.99f;
            Velocity.Y -= 0.25f;
            Size *= 0.89f;
        }

        public void Draw()
        {
            Texture2D baseTex = FargoTexture.Metaballs.BasicCircle.Asset.Value;

            if (ForceBlueMode)
                ModContent.GetInstance<HellZoneMetaball>().AddMetaballFill(new(baseTex, Center - Main.screenPosition, null, 0f, baseTex.Size() / 2f, Size, SpriteEffects.None), 1);
            else
                ModContent.GetInstance<SkeletronMetaball>().AddMetaballFill(new(baseTex, Center - Main.screenPosition, null, 0f, baseTex.Size() / 2f, Size, SpriteEffects.None), 1);
        }
    }

    /*
    public class HellZoneMetaball : SkeletronMetaball
    {
        public override bool HellZone => true;
    }
    */
}
