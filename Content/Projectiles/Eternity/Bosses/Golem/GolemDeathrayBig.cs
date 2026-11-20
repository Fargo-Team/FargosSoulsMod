 
using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.Golem
{
    public class GolemDeathrayBig : ModProjectile
    {
        public override string Texture => "FargowiltasSouls/Assets/Textures/AdditiveTextures/BlobGlow";

        public override void SetDefaults()
        {
            Projectile.width = 25;
            Projectile.height = 10;

            Projectile.Opacity = 0;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }

        public ref float Timer => ref Projectile.ai[1];
        public ref float Tick => ref Projectile.localAI[0];
        public ref float LaserLength => ref Projectile.localAI[1];

        public int MaxTime = 120;
        public Vector2 StoredPos;

        public int Direction => Math.Sign(-Projectile.velocity.Y);
        public float Progress(float adjust = 0) => MathF.Sin(0.5f + Timer * MathHelper.Pi / (MaxTime * adjust)) * Projectile.scale;

        public override void AI()
        {
            if (++Timer > MaxTime)
            {
                Projectile.Kill();
                return;
            }

            if (Tick == 0)
            {
                Tick = 1;
                StoredPos = Projectile.Center;

                TickEffects();
            }

            Projectile.Opacity = Progress(1);
            Projectile.Center = StoredPos;

            int max = 250;
            LaserLength = max * Progress(1);

            SpawnParticles();
        }

        public override void ModifyDamageHitbox(ref Rectangle hitbox) => hitbox = GetHitbox(Projectile.Center);

        private void SpawnParticles()
        {
            int direction = Math.Sign(Projectile.velocity.Y);
            int amount = 2;
            float scale = 50;

            for (int i = 0; i < amount; i++)
            {
                Vector2 velocity = new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), Main.rand.NextFloat(5, 0.5f)) * direction;
                Vector2 spawnPos = Main.rand.NextVector2FromRectangle(GetHitbox(Projectile.Center));

                ModContent.GetInstance<FlameMetaball>().CreateParticle(spawnPos, velocity, scale);
            }
        }

        private void TickEffects()
        {
            SoundEngine.PlaySound(SoundID.Item20, Projectile.Center);

            bool recolor = SoulConfig.Instance.BossRecolors && WorldSavingSystem.EternityMode;

            int amount = 32;
            for (int i = 0; i < amount; i++)
            {
                var d = Dust.NewDustPerfect(Projectile.Center, recolor ? 180 : DustID.Torch, Scale: Main.rand.NextFloat(2, 3));
                d.velocity = Main.rand.NextVector2CircularEdge(12, 12);
                d.noGravity = true;
            }
        }

        public Rectangle GetHitbox(Vector2 position)
        {
            int width = 20;
            int height = 250;
            int heightOffset = height / 2;

            Rectangle rectangle = new(0, 0, width, height);
            rectangle.X += (int)position.X - width / 2;
            rectangle.Y += (int)position.Y - height / 2 - heightOffset;

            if (Direction < 0) // down
            {
                rectangle.Y += height;
            }

            return rectangle;
        }
        private static Core.WrapperShaderData<ShaderEffect.Projectiles.GolemGeyserShader.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            var texture = FargoTexture.Trails.GenericStreak.Asset.Value;
            Vector2 origin = texture.Size() / 2;
            origin.X += texture.Width / 2;

            SpriteEffects effects = SpriteEffects.FlipVertically;
            bool recolor = SoulConfig.Instance.BossRecolors && WorldSavingSystem.EternityMode;
            Color color = (recolor ? Color.Lerp(Color.Cyan, Color.LightSkyBlue, 0.5f) : Color.OrangeRed) * 1.25f;

            Vector2 scale = new Vector2(1, 0.35f) * Projectile.scale * Direction;
            scale = new Vector2(2 * Progress(2f), 0.35f) * Direction;

            Shader ??= ShaderEffect.Projectiles.GolemGeyserShader.CreateAutoloadPass();
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Noise.HarshNoise.Asset.Value;

            Shader.Parameters.extraColor = color.ToVector4();
            Shader.Parameters.time = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.direction = Direction;
            Shader.Parameters.opacity = Projectile.Opacity;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, Shader.Shader, Main.GameViewMatrix.TransformationMatrix);

            Shader.Apply();

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, color * Projectile.Opacity, Projectile.rotation + MathHelper.PiOver2, origin, scale, effects, 0);

            Main.spriteBatch.ResetToDefault();
            return false;
        }
    }
}
