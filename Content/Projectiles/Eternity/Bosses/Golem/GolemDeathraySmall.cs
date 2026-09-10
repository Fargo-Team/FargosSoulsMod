using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Drawing;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.Golem
{
    public class GolemDeathraySmall : BaseDeathray
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Deathrays", "PhantasmalDeathrayGolem");
        public GolemDeathraySmall() : base(60) { }
        public override void AI()
        {
            Vector2? vector78 = null;
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            float num801 = 0.15f;
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] >= maxTime)
            {
                Projectile.Kill();
                return;
            }
            Projectile.scale = (float)Math.Sin(Projectile.localAI[0] * 3.14159274f / maxTime) * 10f * num801;
            if (Projectile.scale > num801)
            {
                Projectile.scale = num801;
            }
            float num804 = Projectile.velocity.ToRotation();
            Projectile.rotation = num804 - 1.57079637f;
            Projectile.velocity = num804.ToRotationVector2();
            float num805 = 3f;
            float num806 = Projectile.width;
            Vector2 samplingPoint = Projectile.Center;
            if (vector78.HasValue)
            {
                samplingPoint = vector78.Value;
            }
            float[] array3 = new float[(int)num805];
            //Collision.LaserScan(samplingPoint, Projectile.velocity, num806 * Projectile.scale, 2400f, array3);
            float growScale = 0.1f + 0.9f * Projectile.localAI[0] / maxTime;
            for (int i = 0; i < array3.Length; i++)
                array3[i] = 320f * growScale;
            float num807 = 0f;
            int num3;
            for (int num808 = 0; num808 < array3.Length; num808 = num3 + 1)
            {
                num807 += array3[num808];
                num3 = num808;
            }
            num807 /= num805;
            float amount = 0.5f;
            Projectile.localAI[1] = MathHelper.Lerp(Projectile.localAI[1], num807, amount);
            Projectile.position -= Projectile.velocity;

            TelegraphEffects();
        }

        public override bool? CanDamage()
        {
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            if (FargoSoulsUtil.HostCheck)
            {
                Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, Projectile.velocity * 8, ModContent.ProjectileType<GolemDeathrayBig>(), Projectile.damage, 0f, Main.myPlayer);
            }
        }

        private void TelegraphEffects()
        {
            if (!Main.rand.NextBool())
                return;

            int direction = Math.Sign(Projectile.velocity.Y);
            int amount = 2;
            float scale = 50;

            for (int i = 0; i < amount; i++)
            {
                Vector2 velocity = new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), Main.rand.NextFloat(5, 0.5f)) * direction;
                Vector2 spawnPos = Projectile.Center + Main.rand.NextVector2Circular(10, 10);

                ModContent.GetInstance<FlameMetaball>().CreateParticle(spawnPos, velocity, scale);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float groundOffset = -15f;
            bool up = Math.Sign(Projectile.velocity.Y) > 0;

            var bloom = FargoAssets.BloomTexture.Value;
            Vector2 bloomOrig = bloom.Size() / 2;

            var effects = up ? SpriteEffects.None : SpriteEffects.FlipVertically;
            bool recolor = SoulConfig.Instance.BossRecolors && WorldSavingSystem.EternityMode;
            Color color = (recolor ? Color.Lerp(Color.Cyan, Color.LightSkyBlue, 0.5f) : Color.OrangeRed) * 1.25f;

            float scaleModifier = 0.02f * MathF.Sin(Main.GlobalTimeWrappedHourly * 10);

            var shader = ShaderManager.GetShader("FargowiltasSouls.GolemGeyserShader");
            shader.SetTexture(FargoAssets.HarshNoise, 1);
            shader.TrySetParameter("mainColor", Color.White.ToVector4());
            shader.TrySetParameter("extraColor", color.ToVector4() * 1.25f);
            shader.TrySetParameter("time", Main.GlobalTimeWrappedHourly);
            shader.TrySetParameter("direction", Math.Sign(Projectile.velocity.Y));
            shader.TrySetParameter("opacity", 1);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, shader.WrappedEffect, Main.GameViewMatrix.TransformationMatrix);
            Main.EntitySpriteDraw(bloom, Projectile.Center + Vector2.UnitY * groundOffset - Main.screenPosition, null, color, 0, bloomOrig, 2 * Projectile.scale + scaleModifier, effects);
            Main.spriteBatch.ResetToDefault();

            bloom = FargoAssets.BloomFlareTexture.Value;
            bloomOrig = bloom.Size() / 2;

            Main.EntitySpriteDraw(bloom, Projectile.Center + Vector2.UnitY * groundOffset - Main.screenPosition, null, color with { A = 0 } * 0.65f, MathHelper.Pi * MathF.Sin(Main.GlobalTimeWrappedHourly * 0.2f), bloomOrig, Projectile.scale + scaleModifier * 0.5f, effects);
            return false;
        }
    }
}