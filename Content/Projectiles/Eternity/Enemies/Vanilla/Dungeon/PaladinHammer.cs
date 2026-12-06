
using FargowiltasSouls.Common.Graphics.Camera;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Dungeon
{
    public class PaladinHammer : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Eternity.Enemies.Vanilla.Dungeon.PaladinHammer.KEY;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 10;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.tileCollide = true;
            Projectile.aiStyle = -1;
            Projectile.timeLeft = 600;
            Projectile.scale = 1;
            Projectile.hostile = true;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.Pi;
            if (Projectile.timeLeft < 30 && Projectile.Opacity == 0)
            {
                if (Projectile.timeLeft > 15)
                    CameraSystem.StartUniversalScreenshake(1, 5);
                Vector2 pos = Projectile.Center + new Vector2(Main.rand.NextFloat(-100, 100), 0);

                for (int j = 0; j < 100; j++)
                {
                    if (!Collision.SolidCollision(pos, 1, 1) && Collision.SolidCollision(pos - new Vector2(0, 8), 1, 1))
                    {
                        j = 100;
                    }
                    else
                    {
                        pos = pos - new Vector2(0, 8);
                    }
                }
                Projectile.NewProjectileDirect(Projectile.GetSource_FromAI(), pos, Vector2.Zero, ModContent.ProjectileType<DungeonDebris>(), (int)(Projectile.damage*0.6f), 1);
            }
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.Opacity = 0;

            if (Projectile.timeLeft > 30)
            {
                Projectile.timeLeft = 30;
                SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
                for (int i = 0; i < 20; i++)
                {
                    Gore.NewGore(Projectile.GetSource_Death(), Projectile.Center, new Vector2(Main.rand.NextFloat(2, 5), 0).RotatedByRandom(MathHelper.TwoPi), Main.rand.Next(61, 64));
                }

            }
            Projectile.velocity = Vector2.Zero;
            return false;
        }

        private static Core.WrapperShaderData<ShaderEffect.Trails.BlobTrail.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            Shader ??= ShaderEffect.Trails.BlobTrail.CreateAutoloadPass();
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;

            Shader.Apply();

            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Noise.Techno1Noise.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            FargoSoulsUtil.RenderTrail(Projectile.oldPos, WidthFunction, ColorFunction, Projectile.Size / 2, Shader.Shader, 25);


            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            Asset<Texture2D> glow = FargoTexture.Content.Projectiles.GlowRingHollow.Asset;
            if (Projectile.timeLeft < 30)
            {
                float x = 1 - Projectile.timeLeft / 30f;
                float lerp = 1 - MathF.Pow(1 - x, 3);
                float size = MathHelper.Lerp(0f, 0.3f, lerp);

                float lerp2 = x * x * x;
                float opacity = MathHelper.Lerp(1, 0, lerp2);
                Main.EntitySpriteDraw(glow.Value, Projectile.Center - Main.screenPosition, null, Color.Yellow * opacity, 0, glow.Size() / 2, size * Projectile.scale, SpriteEffects.None);
            }
            Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition, null, lightColor * Projectile.Opacity, Projectile.rotation, t.Size() / 2, Projectile.scale, SpriteEffects.None);
            return false;
        }



        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.width * 0.8f;
            return MathHelper.SmoothStep(baseWidth, 3.5f, completionRatio);
        }

        public Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(Color.White, Color.Yellow, completionRatio);
        }
    }
}