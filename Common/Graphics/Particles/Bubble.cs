using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Renderers;
using Terraria.ID;

namespace FargowiltasSouls.Common.Graphics.Particles
{
    public class Bubble : BaseParticle
    {
        private static Asset<Texture2D> Texture => Core.AssetReferences.Common.Graphics.Particles.ParticleTextures.Bubble.Asset;
        public bool UseBloom;

        public float BaseOpacity = 1;
        public static int FrameCount => 2;
        public int CurrentFrame = 0;
        public float RotationSpeed;
        public static void Spawn(Vector2 worldPosition, Vector2 velocity, float scale, int lifetime, float baseOpacity = 1, float rotation = 0f, float rotationSpeed = 0f)
        {
            Bubble p = GlobalParticlePools.BubblePool.RequestParticle();
            p.Position = worldPosition;
            p.Velocity = velocity;
            p.DrawColor = Color.White;
            p.Scale = new(scale);
            p.Lifetime = lifetime;
            p.Rotation = rotation;
            p.RotationSpeed = rotationSpeed;
            p.UseBloom = false;

            p.BaseOpacity = baseOpacity;
            p.CurrentFrame = Main.rand.Next(FrameCount);
            GlobalParticleSystem.AddParticleToSystem(p, Layering.DrawLayer.AfterDusts, false);
        }
        public override void Update(ref ParticleRendererSettings settings)
        {
            base.Update(ref settings);

            //Opacity = Utils.GetLerpValue(Lifetime, Lifetime - 20, Time, true);
            if (Time == Lifetime || Collision.SolidCollision(Position, 1, 1))
            {
                Time = Lifetime + 1;
                int max = (int)(Scale.X + Scale.Y);
                for (int i = 0; i < max; i++)
                {
                    Vector2 pos = Position + Main.rand.NextVector2Circular(Scale.X * Texture.Value.Width, Scale.Y * Texture.Value.Width);
                    Dust d = Dust.NewDustPerfect(pos, DustID.BubbleBurst_Blue, (pos - Position) * 0.1f + Velocity * 0.3f, Scale: 0.5f);
                    d.velocity.Y -= 1;
                }
            }

            Scale *= 0.99f;
            Velocity *= 0.96f;
        }
        public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch)
        {
            int height = Texture.Value.Height / FrameCount;
            Rectangle Frame = new(0, CurrentFrame * height, Texture.Value.Width, height);

            Vector2 screenPos = Position - Main.screenPosition;
            Color color = Lighting.GetColor(Position.ToTileCoordinates(), DrawColor);
            spriteBatch.Draw(Texture.Value, screenPos, Frame, color * Opacity * BaseOpacity, Rotation, Frame.Size() / 2, Scale, SpriteEffects.None, 0f);
        }
    }
}
