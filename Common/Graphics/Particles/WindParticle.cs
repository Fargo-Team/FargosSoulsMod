using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Sky;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class WindParticle : Particle, IPixelatedPrimitiveRenderer
    {
        public override string AtlasTextureName => "FargowiltasSouls.ScorchParticle";
        public static int FadeTime => 20;

        public int Timer;
        public bool Tornado;

        public const int TrailLength = 20;
        public Vector2[] OldPos = new Vector2[TrailLength];

        public WindParticle(Vector2 position, Vector2 velocity, Color color, int lifetime, float scale, bool tornado = false)
        {
            Position = position;
            Velocity = velocity;
            DrawColor = color;
            Lifetime = lifetime;
            Scale = Vector2.One * scale;
            Tornado = tornado;
        }

        public override void Update()
        {
            Opacity = Utils.GetLerpValue(Lifetime, Lifetime - FadeTime, Time, true);

            var clamp = Vector2.One * 5;
            Velocity = Vector2.Clamp(Velocity, -clamp, clamp);

            if (Tornado)
            {
                Velocity.X += 2 * MathF.Sin(Time * 0.1f);
            }

            //if (++Timer > 2)
            //{
            //    Timer = 0;

            //    for (int i = 0; i < OldPos.Length; i++)
            //    {
            //        if (i < OldPos.Length)
            //        {
            //            OldPos[i] = Position;
            //        }
            //        else if (i > 0)
            //        {
            //            OldPos[i] = OldPos[i - 1];
            //        }
            //    }
            //}

            if (Time % 15 == 0)
            {
                //Main.NewText("A");

                //for (int i = 0; i < OldPos.Length; i++)
                //{
                //    if (i < OldPos.Length)
                //    {
                //        OldPos[i] = Position;
                //    }
                //    else if (i > 0)
                //    {
                //        OldPos[i] = OldPos[i - 1];
                //    }
                //}
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            for (int i = OldPos.Length - 1; i > 0; i--)
            {
                Vector2 trailPos = OldPos[i] + Scale / 2;
                spriteBatch.Draw(Texture, trailPos, null, DrawColor, Rotation, null, Scale, SpriteEffects.None);
            }

            spriteBatch.Draw(Texture, Position - Main.screenPosition, null, DrawColor * Opacity, Rotation, null, Scale, SpriteEffects.None);
        }

        // primitive drawing
        //PixelationPrimitiveLayer IPixelatedPrimitiveRenderer.LayerToRenderTo => PixelationPrimitiveLayer.BeforeNPCs | PixelationPrimitiveLayer.BeforeProjectiles;

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Scale.X * 0.8f;
            //return MathHelper.SmoothStep(baseWidth, 3.5f, completionRatio);
            return 2;
        }

        public Color ColorFunction(float completionRatio)
        {
            //return Color.Lerp(BaronSky.SkyColor, Color.White, completionRatio);
            return Color.White;
        }

        void IPixelatedPrimitiveRenderer.RenderPixelatedPrimitives(SpriteBatch spriteBatch)
        {
            ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.BlobTrail");
            FargoAssets.ColorNoiseMap.Value.SetTexture1();
            PrimitiveRenderer.RenderTrail(OldPos, new(WidthFunction, ColorFunction, _ => Scale * 10f, Pixelate: true, Shader: shader), 25);
        }
    }
}
