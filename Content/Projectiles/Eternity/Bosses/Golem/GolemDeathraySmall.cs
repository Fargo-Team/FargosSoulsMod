using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.ID;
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
            /*int ai1 = (int)Projectile.ai[1];
            if (Main.npc[ai1].active && Main.npc[ai1].type == NPCID.GolemHeadFree
                && Main.npc[ai1].GetGlobalNPC<NPCs.EModeGlobalNPC>().masoBool[0])
            {
                Projectile.Center = Main.npc[(int)Projectile.ai[1]].Center;
            }
            else
            {
                Projectile.Kill();
                return;
            }*/
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            if (Projectile.localAI[0] == 0f)
            {
                //SoundEngine.PlaySound(SoundID.Zombie104, Projectile.Center);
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
            //num804 += Projectile.ai[0];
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
            //Vector2 vector79 = Projectile.Center + Projectile.velocity * (Projectile.localAI[1] - 14f);
            //for (int num809 = 0; num809 < 2; num809 = num3 + 1)
            //{
            //    float num810 = Projectile.velocity.ToRotation() + (Main.rand.NextBool(2) ? -1f : 1f) * 1.57079637f;
            //    float num811 = (float)Main.rand.NextDouble() * 2f + 2f;
            //    Vector2 vector80 = new((float)Math.Cos((double)num810) * num811, (float)Math.Sin((double)num810) * num811);
            //    int num812 = Dust.NewDust(vector79, 0, 0, DustID.CopperCoin, vector80.X, vector80.Y, 0, default, 1f);
            //    Main.dust[num812].noGravity = true;
            //    Main.dust[num812].scale = 1.7f * growScale;
            //    num3 = num809;
            //}
            //if (Main.rand.NextBool(5))
            //{
            //    Vector2 value29 = Projectile.velocity.RotatedBy(1.5707963705062866, default) * ((float)Main.rand.NextDouble() - 0.5f) * Projectile.width;
            //    int num813 = Dust.NewDust(vector79 + value29 - Vector2.One * 4f, 8, 8, DustID.CopperCoin, 0f, 0f, 100, default, 1.5f);
            //    Dust dust = Main.dust[num813];
            //    dust.velocity *= 0.5f;
            //    Main.dust[num813].scale *= growScale;
            //    Main.dust[num813].velocity.Y = -Math.Abs(Main.dust[num813].velocity.Y);
            //}

            //DelegateMethods.v3_1 = new Vector3(0.3f, 0.65f, 0.7f);
            //Utils.PlotTileLine(Projectile.Center, Projectile.Center + Projectile.velocity * Projectile.localAI[1], (float)Projectile.width * Projectile.scale, new Utils.PerLinePoint(DelegateMethods.CastLight));

            Projectile.position -= Projectile.velocity;

            TelegraphEffects();
        }

        //public override bool? CanDamage()
        //{
        //    return false;
        //}

        //public override Color? GetAlpha(Color lightColor)
        //{
        //    return base.GetAlpha(lightColor) * (0.5f + 0.5f * Projectile.localAI[0] / maxTime);
        //}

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

            Vector2 offset = Projectile.Size / 2;
            Vector2 spawnPos = Main.rand.NextVector2FromRectangle(new((int)Projectile.position.X + (int)offset.X / 2, (int)Projectile.position.Y, Projectile.width - (int)offset.X, Projectile.height - (int)offset.Y));
            int amount = 3;

            for (int i = 0; i < amount; i++)
            {
                bool scorch = Main.rand.NextBool();

                float scale = scorch ? Main.rand.NextFloat(1f, 1.5f) : Main.rand.NextFloat(0.5f, 1f);
                Color color = scorch ? Color.Orange : Color.Lerp(Color.Orange, Color.Gray, 0.85f);
                var p = new ScorchParticle(spawnPos, Projectile.velocity * Main.rand.NextFloat(1, 5), color, 35, scale, ambient: false);
                p.Spawn();
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float groundOffset = -15f;
            bool up = Math.Sign(Projectile.velocity.Y) > 0;

            var bloom = FargoAssets.BloomTexture.Value;
            Vector2 bloomOrig = bloom.Size() / 2;

            var effects = up ? SpriteEffects.None : SpriteEffects.FlipVertically;
            Color color = Color.OrangeRed * 1.25f;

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