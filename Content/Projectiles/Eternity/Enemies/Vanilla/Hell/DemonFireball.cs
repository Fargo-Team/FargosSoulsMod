using System;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Hell
{
    public class DemonFireball : ModProjectile
    {
        public const int TrailLength = 10;
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.DD2BetsyFireball);

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = TrailLength;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.DD2BetsyFireball);
            Projectile.width = Projectile.height = 32;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
            Projectile.hostile = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60 * 5;
            Projectile.Opacity = 1f;
            Projectile.alpha = 0;
        }
        public ref float StartingY => ref Projectile.ai[2];
        public override void AI()
        {
            if (StartingY == 0)
                StartingY = Projectile.Center.Y;
            Projectile.velocity.Y += 0.6f;

            Projectile.rotation = Projectile.velocity.ToRotation() + (float)Math.PI / 2f;
            if (Projectile.velocity.Y > 0 && Projectile.Center.Y > StartingY)
                Projectile.tileCollide = true;

            Vector2 pos = Projectile.Center + Main.rand.NextVector2Circular(Projectile.width, Projectile.height) / 2;
            Dust d = Dust.NewDustPerfect(pos, DustID.Torch, Scale: Projectile.scale);
            d.velocity -= Projectile.velocity / 2;
            d.noGravity = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 120);
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 20; i++)
            {
                Vector2 pos = Projectile.Center + Main.rand.NextVector2Circular(Projectile.width, Projectile.height) / 2;
                Dust d = Dust.NewDustPerfect(pos, DustID.Torch, Scale: Projectile.scale * 1.5f);
                d.velocity = Main.rand.NextVector2Circular(Projectile.width, Projectile.height) / 4;
                d.noGravity = true;
            }
        }
        private static Core.WrapperShaderData<ShaderEffect.Projectiles.HellFireballShader.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            /*float radius = Projectile.width * Projectile.scale / 2;
            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoTexture.Noise.WavyNoise.Asset;
            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return false;

            Vector2 auraPos = Projectile.Center;
            var maxOpacity = Projectile.Opacity * 0.7f;

            Shader ??= ShaderEffect.Projectiles.HellFireballShader.CreateAutoloadPass();

            Shader.Parameters.colorMult = 7.35f;
            Shader.Parameters.time = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.radius = radius;
            Shader.Parameters.screenPosition = Main.screenPosition;
            Shader.Parameters.screenSize = Main.ScreenSize.ToVector2();


            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;
            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);

            Vector2[] anchorPoints = new Vector2[ProjectileID.Sets.TrailCacheLength[Type]];
            float[] opacities = new float[ProjectileID.Sets.TrailCacheLength[Type]];

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i++)
            {
                var oldOpacity = maxOpacity * (ProjectileID.Sets.TrailCacheLength[Type] - (float)i) / (float)ProjectileID.Sets.TrailCacheLength[Type];
                Vector2 oldCenter = Projectile.oldPos[i] + Projectile.Size / 2;
                anchorPoints[i] = oldCenter;
                opacities[i] = oldOpacity;
            }

            Shader.Parameters.anchorPoints = anchorPoints;
            Shader.Parameters.opacities = opacities;


            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, Shader.Shader, Main.GameViewMatrix.TransformationMatrix);
            Shader.Apply();
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);*/

            Texture2D t = TextureAssets.Projectile[Type].Value;
            int num156 = t.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, t.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            Color color26 = Color.Lerp(Color.DarkRed, Color.White, 0.6f);
            color26 = Projectile.GetAlpha(color26);
            color26.A = (byte)Projectile.alpha;

            SpriteEffects effects = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
            {
                float lerpamount = 0;
                if (i > 3 && i < 5)
                    lerpamount = 0.6f;
                if (i >= 5)
                    lerpamount = 0.8f;

                Color color27 = Color.Lerp(Color.Lerp(Color.DarkRed, Color.White, 0.6f), Color.Red, lerpamount) * 0.75f * 0.5f;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                float scale = Projectile.scale * (ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Main.EntitySpriteDraw(t, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, scale * 0.8f, effects, 0);
            }

            Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color26, Projectile.rotation, origin2, Projectile.scale * 0.8f, effects, 0);

            return false;
        }
    }
}