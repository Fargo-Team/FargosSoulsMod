using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Misc
{
    public class WiffleBall : ModProjectile
    {
        public override bool IsLoadingEnabled(Mod mod) => false;
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.WiffleBall.KEY;
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.timeLeft = 1800;
            Projectile.DamageType = DamageClass.Melee;
            ProjectileID.Sets.TrailCacheLength[Type] = 9;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);

            if (Projectile.ai[0] != 1 && Hit > 0 && Projectile.velocity != oldVelocity)
            {
                if (Projectile.velocity.X != oldVelocity.X)
                    Projectile.velocity.X = -oldVelocity.X / 2;
                if (Projectile.velocity.Y != oldVelocity.Y)
                    Projectile.velocity.Y = -oldVelocity.Y / 2;
                Projectile.ai[0] = 1;
                Projectile.netUpdate = true;
                return false;
            }

            return base.OnTileCollide(oldVelocity);
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            if (Hit != 0)
            {
                for (int i = 0; i < 24; i++)
                {
                    int p = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch);
                    Main.dust[p].velocity = Projectile.velocity.RotatedByRandom(MathHelper.PiOver2 * 0.3f) * Main.rand.NextFloat(0.1f, 0.5f);
                }
            }
            for (int i = 0; i < 10; i++)
            {
                int p = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GolfPaticle);
                Main.dust[p].noGravity = true;
                Main.dust[p].velocity = Main.dust[p].velocity / 2 + Projectile.velocity / 2;
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (Hit != 0)
            {
                float n = 0;
                if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center - Projectile.velocity, Projectile.width, ref n))
                {
                    return true;
                }
            }
            return base.Colliding(projHitbox, targetHitbox);
        }
        public ref float Hit => ref Projectile.ai[2];
        public override bool? CanHitNPC(NPC target)
        {
            if (Hit == 0)
                return false;
            return base.CanHitNPC(target);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 120);
        }
        public override void AI()
        {
            Projectile.rotation += 0.1f * Projectile.direction;
            if (Projectile.velocity.Y < 20)
            {
                Projectile.velocity.Y += 0.3f;
            }
            if (Hit != 0)
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch);
            }
            base.AI();
        }

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 1.3f;
            return MathHelper.SmoothStep(baseWidth, 3.5f, completionRatio);
        }

        public static Color ColorFunction(float completionRatio)
        {
            Color color = Color.OrangeRed;
            if (completionRatio < 0.25f)
            {
                color = Color.Lerp(Color.Lerp(Color.Yellow, Color.White, 0.6f), Color.OrangeRed, MathF.Pow(completionRatio / 0.25f, 0.5f));

            }

            return Color.Lerp(color, Color.Transparent, completionRatio) * 0.7f;
        }

        private static Core.WrapperShaderData<ShaderEffect.Trails.BlobTrail.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            if (Hit != 0)
            {
                Shader ??= ShaderEffect.Trails.BlobTrail.CreateAutoloadPass();
                Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;

                Shader.Apply();

                Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
                Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
                Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Trails.FadedStreak.Asset.Value;
                Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

                FargoSoulsUtil.RenderTrail(Projectile.oldPos, WidthFunction, ColorFunction, Projectile.Size / 2, Shader.Shader, 10);
            }

            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            if (Hit == 0)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                for (int i = 0; i < Projectile.oldPos.Length; i++)
                {
                    Main.EntitySpriteDraw(t.Value, Projectile.oldPos[i] + Projectile.Size / 2 - Main.screenPosition, null, lightColor with { A = 150 } * MathHelper.Lerp(1f, 0.5f, (float)i / Projectile.oldPos.Length), Projectile.oldRot[i], t.Size() / 2, MathHelper.Lerp(1f, 0.5f, (float)i / Projectile.oldPos.Length), SpriteEffects.None);
                }
                Main.spriteBatch.ResetToDefault();
            }
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}
