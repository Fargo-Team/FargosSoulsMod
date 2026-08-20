using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;

namespace FargowiltasSouls.Assets.Particles
{
    public class SmokeParticle : Particle
    {
        public int Variant;

        public float ScaleGrowRate;

        public float RotationOffset;

        public bool FadeGray;

        public override int FrameCount => 8;

        public override string AtlasTextureName => "FargowiltasSouls.SmokeParticle";

        public override BlendState BlendState => BlendState.NonPremultiplied;

        public SmokeParticle(Vector2 position, Vector2 velocity, Color color, int lifetime, float scale, float scaleGrowRate, float rotationOffset, bool fadeGray = true)
        {
            Position = position;
            Velocity = velocity;
            DrawColor = color;
            Scale = Vector2.One * scale;
            Variant = Main.rand.Next(FrameCount);
            Lifetime = lifetime;
            ScaleGrowRate = scaleGrowRate;
            RotationOffset = rotationOffset;
            FadeGray = fadeGray;
        }

        public override void Update()
        {
            Rotation = Velocity.ToRotation() + RotationOffset;
            Velocity *= 0.89f;
            Scale += Vector2.One * LifetimeRatio * ScaleGrowRate;

            int area = (int)(Scale.X * 50f);
            if (Collision.SolidCollision(Position - Vector2.One * area * 0.5f, area, area) && LifetimeRatio >= 0.6f)
            {
                Time += 9;
                Velocity *= 0.75f;
            }
            if (FadeGray)
            {
                DrawColor = Color.Lerp(DrawColor, Color.White, 0.055f);
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            float opacity = Utils.GetLerpValue(0, 0.02f, LifetimeRatio, true) * Utils.GetLerpValue(1f, 0.4f, LifetimeRatio, true) * 0.75f;
            int horizontalFrame = (int)MathF.Round(MathHelper.Lerp(0f, 2f, LifetimeRatio));
            int width = 28;
            int height = 28;
            Rectangle frame = new(width * horizontalFrame, height * Variant, width, height);

            Vector2 origin = Vector2.Zero;
            float x = MathHelper.Clamp(frame.X + Texture.Frame.X, Texture.Frame.X, Texture.Frame.X + Texture.Frame.Width - width);
            float y = MathHelper.Clamp(frame.Y + Texture.Frame.Y, Texture.Frame.Y, Texture.Frame.Y + Texture.Frame.Height - height);
            Rectangle frameOnAtlas = new((int)x, (int)y, (int)width, (int)height);
            Vector2 offset = new Vector2(-28, -28).RotatedBy(Rotation);
            spriteBatch.Draw(Texture.Atlas.Texture.Value, Position - Main.screenPosition + offset, frameOnAtlas, Lighting.GetColor(Position.ToTileCoordinates(), DrawColor) * opacity, Rotation, origin, Scale * 2f, 0, 0f);
        }
    }
}
