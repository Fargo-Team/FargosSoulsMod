using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class PalladOrb : ModProjectile
    {
        public const int TrailLength = 6;
        public override string Texture => FargoTexture.Content.Projectiles.Accessories.Souls.PalladOrb.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;

            ProjectileID.Sets.TrailCacheLength[Projectile.type] = TrailLength;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.timeLeft = 600;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.scale = 1f;

            FargowiltasSouls.MutantMod.Call("LowRenderProj", Projectile);
        }

        public override void AI()
        {
            if (Projectile.velocity.Length() < 32f) //accelerate over time
            {
                Projectile.velocity = Vector2.Normalize(Projectile.velocity) * (Projectile.velocity.Length() + 32f / 300f);
            }

            NPC npc = FargoSoulsUtil.NPCExists(Projectile.ai[0]);
            if (npc != null)
            {
                Projectile.velocity = Projectile.SafeDirectionTo(npc.Center) * Projectile.velocity.Length();
            }
            else
            {
                if (++Projectile.localAI[0] > 6f)
                {
                    Projectile.localAI[0] = 1f;
                    Projectile.ai[0] = FargoSoulsUtil.FindClosestHostileNPC(Projectile.Center, 1500);
                    Projectile.netUpdate = true;
                }
            }

            if (Projectile.localAI[1] == 0)
            {
                Projectile.localAI[1] = 1;
                SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            }

            int index2 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, Main.rand.NextBool() ? 174 : 259, 0f, 0f, 100, new Color(), 1f);
            Main.dust[index2].noGravity = true;
            Main.dust[index2].velocity *= 3;
            int index3 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, Main.rand.NextBool() ? 174 : 259, 0f, 0f, 100, new Color(), 1f);
            Main.dust[index3].velocity *= 2f;
            Main.dust[index3].noGravity = true;

            Projectile.rotation += 0.4f;

            if (++Projectile.frameCounter > 3)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= Main.projFrames[Projectile.type])
                    Projectile.frame = 0;
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (timeLeft > 0)
            {
                Projectile.timeLeft = 0;
                Projectile.position = Projectile.Center;
                Projectile.width = 500;
                Projectile.height = 500;
                Projectile.Center = Projectile.position;
                Projectile.penetrate = -1;
                Projectile.Damage();
            }

            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);

            for (int i = 0; i < 20; i++)
            {
                int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 100, default, 1f);
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity = Projectile.velocity.RotatedByRandom(MathHelper.PiOver2 * 0.2f);
                dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 100, default, 1f);
                Main.dust[dust].velocity = Projectile.velocity.RotatedByRandom(MathHelper.PiOver2 * 0.2f) * 0.5f;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.timeLeft > 0)
                Projectile.Kill();
        }
        //private static Core.WrapperShaderData<ShaderEffect.Projectiles.HellFireballShader.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            /*float radius = Projectile.width / 2;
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
            Shader.Parameters.screenPosition =Main.screenPosition;
            Shader.Parameters.screenSize =Main.ScreenSize.ToVector2();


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
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity;
        }
    }
}