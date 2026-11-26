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
    public class CosmosMetaball : Metaball
    {
        public override IEnumerable<Texture2D> LayerTextures => [FargoTexture.Metaballs.CosmosMetaballLayer.Asset.Value];

        public override bool ShouldRender => CosmosMetaballParticle.CosmosMetaball.Count >= 1;

        public override Color EdgeColor(int drawLayer) => Color.Lerp(Color.MediumPurple, Color.DarkBlue, 0.6f);

        public override bool FixedToScreen => false;

        public override DrawLayer[] DrawLayers => [DrawLayer.AfterNPCs, DrawLayer.AfterDusts];

        internal override void Update()
        {
            foreach (var p in CosmosMetaballParticle.CosmosMetaball)
                p.Update();

            CosmosMetaballParticle.CosmosMetaball.RemoveAll(p => p.Size <= 0.05f);
        }

        internal override void PreDrawCallContent()
        {
            foreach (var p in CosmosMetaballParticle.CosmosMetaball)
                p.Draw();
        }

        internal override void ClearInstances()
        {
            CosmosMetaballParticle.CosmosMetaball.Clear();
        }
        /*

        public override bool LayerIsFixedToScreen(int layerIndex) => false;

        public override bool ShouldKillParticle(MetaballInstance particle) => particle.Size <= 7f && particle.ExtraInfo[0] == 0;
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
        */
    }

    public class CosmosMetaballParticle
    {
        internal static List<CosmosMetaballParticle> CosmosMetaball { get; private set; } = [];

        public float Size;
        public Vector2 Velocity;
        public Vector2 Center;

        public float SizeToGrow;

        public float RiseSpeed;

        //public DrawLayer Layer;

        private CosmosMetaballParticle(Vector2 center, Vector2 velocity, float size, float sizeToGrow, float riseSpeed)
        {
            Size = size;
            Velocity = velocity;
            Center = center;
            SizeToGrow = sizeToGrow;
            RiseSpeed = riseSpeed;
        }

        public void Update()
        {
            Velocity.X *= 0.99f;
            Center += Velocity;
            if (Size < SizeToGrow)
            {
                if (Velocity.Y < RiseSpeed * 3)
                    Velocity.Y += RiseSpeed;
                Size *= 1.1f;
            }
            else
            {
                SizeToGrow = 0;
                Size *= 0.9f;
                Velocity.Y *= 0.9f;
            }
        }

        public static void SpawnParticle(Vector2 center, Vector2 velocity, float size, float sizeToGrow, float riseSpeed)
        {
            CosmosMetaball.Add(new(center, velocity, size, sizeToGrow, riseSpeed));
        }

        public void Draw()
        {
            Texture2D baseTex = FargoTexture.Metaballs.CosmosMetaballBase.Asset.Value;
            
            ModContent.GetInstance<CosmosMetaball>().AddMetaballFill(new(baseTex, Center - Main.screenPosition, null, 0f, baseTex.Size() / 2f, Size, SpriteEffects.None), 1);
        }
    }
}
