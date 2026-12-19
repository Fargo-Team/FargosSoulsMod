using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics;
using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.MutantBoss
{
    public class MutantDeathray3 : BaseDeathray
    {

        public override string Texture => FargoTexture.Content.Projectiles.Deathrays.PhantasmalDeathray.KEY;
        public MutantDeathray3() : base(270, grazeCD: 30) { }
        public override void SetDefaults()
        {
            base.SetDefaults();
            CooldownSlot = -1; //iframe interaction with prime lol
        }

        float displayMaxTime;
        public Vector2 offset = Vector2.Zero;
        public override void OnSpawn(IEntitySource source)
        {
            offset.X = Main.rand.Next(-3,3);
            offset.Y = Main.rand.Next(-3, 3);
        }
        public override void AI()
        {
            Vector2? vector78 = null;
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }

            Projectile.position -= Projectile.velocity;

            float DECELERATION = ModeHandler.MasochistMode ? 0.9716f : 0.9712f;

            NPC npc = FargoSoulsUtil.NPCExists(Projectile.ai[1], ModContent.NPCType<MutantBoss>());
            if (Projectile.localAI[0] == 0f)
            {
                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(FargosSoundRegistry.TwinsDeathray with { Pitch = -0.4f, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew }, Projectile.Center);
                    SoundEngine.PlaySound(FargosSoundRegistry.DiffractorLoop with { Volume = 0.6f, IsLooped = true, PauseBehavior = PauseBehavior.PauseWithGame }, Projectile.Center, delegate (ActiveSound s)
                    {
                        s.Volume = 0.6f;
                        s.Position = Projectile.Center;
                        if (Main.gameMenu || Projectile == null || !Projectile.Alive())
                            return false;

                        return true;
                    });
                }

                displayMaxTime = Math.Min(maxTime, Projectile.timeLeft + 2);
            }
            float num801 = 1f;
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] >= maxTime)
            {
                Projectile.Kill();
                return;
            }
            Projectile.scale = (float)Math.Sin(Projectile.localAI[0] * 3.14159274f / displayMaxTime) * 6f * num801;
            if (Projectile.scale > num801)
                Projectile.scale = num801;
            float num804 = Projectile.velocity.ToRotation();

            if (Projectile.localAI[0] > 45 && Projectile.localAI[0] < maxTime - 120)
                Projectile.ai[0] *= DECELERATION;
            num804 += Projectile.ai[0];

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
            //Collision.LaserScan(samplingPoint, Projectile.velocity, num806 * Projectile.scale, 3000f, array3);
            for (int i = 0; i < array3.Length; i++)
                array3[i] = 3000f;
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
            Vector2 vector79 = Projectile.Center + Projectile.velocity * (Projectile.localAI[1] - 14f);
            for (int num809 = 0; num809 < 2; num809 = num3 + 1)
            {
                float num810 = Projectile.velocity.ToRotation() + (Main.rand.NextBool(2) ? -1f : 1f) * 1.57079637f;
                float num811 = (float)Main.rand.NextDouble() * 2f + 2f;
                Vector2 vector80 = new((float)Math.Cos((double)num810) * num811, (float)Math.Sin((double)num810) * num811);
                int num812 = Dust.NewDust(vector79, 0, 0, DustID.CopperCoin, vector80.X, vector80.Y, 0, default, 1f);
                Main.dust[num812].noGravity = true;
                Main.dust[num812].scale = 1.7f;
                num3 = num809;
            }
            if (Main.rand.NextBool(5))
            {
                Vector2 value29 = Projectile.velocity.RotatedBy(1.5707963705062866, default) * ((float)Main.rand.NextDouble() - 0.5f) * Projectile.width;
                int num813 = Dust.NewDust(vector79 + value29 - Vector2.One * 4f, 8, 8, DustID.CopperCoin, 0f, 0f, 100, default, 1.5f);
                Dust dust = Main.dust[num813];
                dust.velocity *= 0.5f;
                Main.dust[num813].velocity.Y = -Math.Abs(Main.dust[num813].velocity.Y);
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<CurseoftheMoonBuff>(), 240);
            if (ModeHandler.EternityMode)
                target.AddBuff(ModContent.BuffType<MutantFangBuff>(), 180);
        }
        private static Core.WrapperShaderData<ShaderEffect.Trails.MutantPrimeShader.Parameters>? Deathray;
        public float WidthFunction(float x)
        {
            float width = Projectile.width * Projectile.scale * 2f;
            float s = 0.08f;
            if (x < s)
                return MathHelper.SmoothStep(width * 0.1f, width, x / s);
            return width;
        }
        public static Color ColorFunction(float x)
        {
            var col = new Color(255, 160, 125, 255);
            return col;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Noise.Techno1Noise.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            Deathray ??= ShaderEffect.Trails.MutantPrimeShader.CreateAutoloadPass();
            Deathray.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            Deathray.Parameters.mainColor = new Vector4(0.929f, 0.337f, 0.337f, 1);
            Deathray.Parameters.offset = offset;
            Deathray.Parameters.Photosensitive = ClientConfig.Instance.PhotosensitivityMode;

            Deathray.Apply();

            List<Vector2> laserPositions = Projectile.GetLaserControlPoints(12, drawDistance);

            FargoSoulsUtil.RenderTrail(laserPositions.ToArray(), WidthFunction, ColorFunction, Projectile.Size * 0, Deathray.Shader, 10, CustomBlendStates.LightenOnly);

            return false;
        }
    }
}