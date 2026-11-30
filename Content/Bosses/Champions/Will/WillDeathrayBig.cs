using System;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Camera;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Will
{
    public class WillDeathrayBig : BaseDeathray
    {
        public override string Texture => "FargowiltasSouls/Content/Bosses/Champions/Will/WillDeathray";

        public WillDeathrayBig() : base(20, hitboxModifier: ModeHandler.MasochistMode ? 1f : 0.75f, drawDistance: 3600, sheeting: TextureSheeting.Horizontal) { }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.projFrames[Projectile.type] = 5;
            ProjectileID.Sets.DrawScreenCheckFluff[Projectile.type] = 99999999;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            CooldownSlot = ImmunityCooldownID.Bosses;
        }

        public override bool? CanDamage()
        {
            return Projectile.scale == 10f;
        }

        public override void AI()
        {
            Projectile.damage = 12;
            Vector2? vector78 = null;
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }

            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            if (Projectile.localAI[0] == 0f)
            {
                SoundEngine.PlaySound(SoundID.DD2_BetsyWindAttack, new Vector2(Projectile.Center.X, Main.LocalPlayer.Center.Y));
                SoundEngine.PlaySound(FargosSoundRegistry.BaronDashP2, new Vector2(Projectile.Center.X, Main.LocalPlayer.Center.Y));
            }
            float num801 = 10f;
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] >= maxTime)
            {
                Projectile.Kill();
                return;
            }
            Projectile.scale = (float)Math.Sin(Projectile.localAI[0] * 3.14159274f / maxTime) * 1.5f * num801;
            if (Projectile.scale > num801)
            {
                Projectile.scale = num801;
            }

            float num804 = Projectile.velocity.ToRotation() - 1.57079637f;
            Projectile.rotation = num804;
            num804 += 1.57079637f;
            Projectile.velocity = num804.ToRotationVector2();
            float num805 = 3f;
            float num806 = Projectile.width;
            Vector2 samplingPoint = Projectile.Center;
            if (vector78.HasValue)
            {
                samplingPoint = vector78.Value;
            }
            float[] array3 = new float[(int)num805];
            for (int i = 0; i < array3.Length; i++)
                array3[i] = 4000f;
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

            if (Main.LocalPlayer.active && !Main.dedServ)
            {
                CameraSystem.StartUniversalScreenshake(5, 5);
            }

            if (Projectile.localAI[0] < maxTime / 2)
            {
                const int increment = 100;
                for (int i = 0; i < array3[0]; i += increment)
                {
                    float offset = i + Main.rand.NextFloat(-increment, increment);
                    Vector2 spawnPos = Projectile.position + Projectile.velocity * offset;
                    if (Math.Abs(spawnPos.Y - Main.LocalPlayer.Center.Y) > Main.screenHeight * 0.75f)
                        continue;
                    float spawnRange = Projectile.scale * 16f;
                    Vector2 pos = Projectile.position + Projectile.velocity * offset + Projectile.velocity.RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloat(-spawnRange, spawnRange);
                    ParticleSpawnSettings p = new() { SpawnPosition = pos, Velocity = new((pos.X - Projectile.Center.X) * 0.05f, -5f), Scale = new(0.15f, 0.5f), Lifetime = Main.rand.Next(20, 41), AdjustToLightColor = false, DrawColor = Color.Lerp(Color.White, Color.Goldenrod, Main.rand.NextFloat(0.5f, 1f)) * 0.8f };
                    SparkParticleEmitter.SpawnGravitySpark(p, 0.2f);
                    /*int d = Dust.NewDust(Projectile.position + Projectile.velocity * offset + Projectile.velocity.RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloat(-spawnRange, spawnRange),
                        Projectile.width, Projectile.height, DustID.Firework_Yellow, Scale: 0.6f);
                    Main.dust[d].velocity.X += (Main.dust[d].position.X - Projectile.Center.X) * 0.05f;
                    Main.dust[d].velocity.Y -= 5f;*/
                }
            }

            if (++Projectile.frame >= Main.projFrames[Projectile.type])
                Projectile.frame = 0;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (ModeHandler.EternityMode)
                target.AddBuff(ModContent.BuffType<DaybrokenBuff>(), 120);
            else target.AddBuff(BuffID.OnFire, 300);
        }

        private static Core.WrapperShaderData<Core.AssetReferences.Assets.Effects.Shaders.BaronTornadoShader.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            var spriteBatch = Main.spriteBatch;
            Vector2 basePos = Projectile.Center with { Y = Main.screenPosition.Y };
            Vector2 position = basePos - Main.screenPosition;
            int tornadoWidth = 600;

            var pixel = TextureAssets.MagicPixel.Value;
            Rectangle frame = new((int)position.X - tornadoWidth / 2, (int)position.Y, tornadoWidth, Main.screenHeight);
            Color color = Color.White;

            Shader ??= Core.AssetReferences.Assets.Effects.Shaders.BaronTornadoShader.CreateAutoloadPass();

            spriteBatch.GraphicsDevice.Textures[1] = FargoTexture.Noise.TurbulentNoise.Asset.Value;
            spriteBatch.GraphicsDevice.Textures[2] = FargoTexture.Noise.WavyNoise.Asset.Value;
            spriteBatch.GraphicsDevice.SamplerStates[2] = SamplerState.LinearWrap;

            Color mainColor = Color.Lerp(Color.PaleGoldenrod, Color.Yellow, 0.3f);

            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.opacity = 1f;
            Shader.Parameters.mainColor = mainColor.ToVector4();
            Shader.Parameters.widthMul = Projectile.scale * 0.05f * (ModeHandler.MasochistMode ? 1f : 0.75f);
            Shader.Parameters.topMul = 1.1f;

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, Shader.Shader, Main.GameViewMatrix.TransformationMatrix);

            Shader.Apply();

            Main.spriteBatch.Draw(pixel, frame, color);

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            return false;
        }
    }
}