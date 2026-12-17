using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Camera;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Deathrays
{
    public class PhantasmalDeathrayWOF : BaseDeathray
    {
        public override string Texture => FargoTexture.Content.Projectiles.Deathrays.PhantasmalDeathrayWOF.KEY;
        public PhantasmalDeathrayWOF() : base(Fargowiltas.Fargowiltas.SwarmActive ? 45 : 90) { }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override void SetDefaults()
        {
            Projectile.hide = false;
            base.SetDefaults();
        }
        public float widthJitter = 1f;
        public override void AI()
        {
            Vector2? vector78 = null;
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            NPC npc = FargoSoulsUtil.NPCExists(Projectile.ai[1], NPCID.WallofFleshEye);
            if (npc == null)
            {
                Projectile.Kill();
                return;
            }
            else
            {
                Projectile.Center = npc.Center + (npc.width - 36) * Vector2.UnitX.RotatedBy(npc.rotation + (npc.direction > 0 ? 0 : MathHelper.Pi));
            }
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            if (Projectile.localAI[0] == 0f)
            {
                SoundEngine.PlaySound(FargosSoundRegistry.WoFDeathray, Projectile.Center, delegate (ActiveSound s)
                {
                    s.Position = Projectile.Center;
                    return true;
                });
            }
            float maxScale = 1f;
            if (ModeHandler.MasochistMode)
            {
                maxScale = 5f;
                CameraSystem.StartUniversalScreenshake(6, 5);
            }
            else
                CameraSystem.StartUniversalScreenshake(3, 5);
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] >= maxTime)
            {
                Projectile.Kill();
                return;
            }
            Projectile.scale = (float)Math.Sin(Projectile.localAI[0] * 3.14159274f / maxTime) * 5f * maxScale;
            if (Projectile.scale > maxScale)
            {
                Projectile.scale = maxScale;
            }

            float cachedNPCRotation = Projectile.ai[2];
            Projectile.velocity = (cachedNPCRotation + (npc.direction > 0 ? 0 : MathHelper.Pi)).ToRotationVector2();
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;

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
                int num812 = Dust.NewDust(vector79, 0, 0, DustID.Blood, vector80.X, vector80.Y, 0, default, 1f);
                Main.dust[num812].noGravity = true;
                Main.dust[num812].scale = 1.7f;
                num3 = num809;
            }
            if (Main.rand.NextBool(5))
            {
                Vector2 value29 = Projectile.velocity.RotatedBy(1.5707963705062866, default) * ((float)Main.rand.NextDouble() - 0.5f) * Projectile.width;
                int num813 = Dust.NewDust(vector79 + value29 - Vector2.One * 4f, 8, 8, DustID.Blood, 0f, 0f, 100, default, 1.2f);
                Dust dust = Main.dust[num813];
                dust.velocity *= 0.5f;
                Main.dust[num813].velocity.Y = -Math.Abs(Main.dust[num813].velocity.Y);
            }

            const int increment = 100;
            for (int i = 0; i < array3[0]; i += increment)
            {
                if (!Main.rand.NextBool(5))
                    continue;
                float offset = i + Main.rand.NextFloat(-increment, increment);
                if (offset < 0)
                    offset = 0;
                if (offset > array3[0])
                    offset = array3[0];
                int d = Dust.NewDust(Projectile.position + Projectile.velocity * offset,
                    Projectile.width, Projectile.height, DustID.Water_BloodMoon, 0f, 0f, 0, default, 1.5f);
                Main.dust[d].noGravity = true;
                Main.dust[d].velocity *= 3f;
            }
            if (ModeHandler.MasochistMode && Projectile.Colliding(Projectile.Hitbox, Main.LocalPlayer.Hitbox))
            {
                Main.LocalPlayer.velocity += Projectile.velocity.SafeNormalize(Vector2.Zero) * 1.2f;
            }

            widthJitter += 1.5f;
        }
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (ModeHandler.MasochistMode)
                modifiers.Knockback *= 0;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<SmiteBuff>(), 60 * 10);
            if (ModeHandler.MasochistMode && Main.zenithWorld)
                target.AddBuff(ModContent.BuffType<UnstableBuff>(), 300);
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (Projectile.hide)
                behindNPCs.Add(index);
        }
        private static Core.WrapperShaderData<ShaderEffect.Trails.WOFDeathray.Parameters>? Deathray;
        public virtual float WidthFunction(float x)
        {
            float width = Projectile.width * Projectile.scale;
            float s = ModeHandler.MasochistMode ? 0.08f : 0.03f;
            if (x < s)
                return ModeHandler.MasochistMode
                    ? MathHelper.SmoothStep(width * 0.1f, width, MathF.Sqrt(x) * 4) + (MathF.Sin(MathHelper.Lerp((width * 1.2f) + widthJitter, width, x)) * -10)
                    : MathHelper.SmoothStep(width * 0.1f, width, MathF.Sqrt(x) * 9) + (MathF.Sin(MathHelper.Lerp((width * 2.5f) + widthJitter, width, x)) * -5);
            return ModeHandler.MasochistMode
                ? width + (MathF.Sin(MathHelper.Lerp((width * 1.2f) + widthJitter, width, x)) * -10)
                : width + (MathF.Sin(MathHelper.Lerp((width * 2.5f) + widthJitter, width, x)) * -5);
        }
        public static Color ColorFunction(float x)
        {
            var col = Color.Red;
            col.A = 255;
            return col;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Noise.HoneycombNoise.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            Deathray ??= ShaderEffect.Trails.WOFDeathray.CreateAutoloadPass();
            Deathray.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            Deathray.Parameters.scalingTime = Projectile.localAI[0];
            Deathray.Parameters.laserDirection = Projectile.velocity;
            Deathray.Parameters.screenPosition = Main.screenPosition;
            Deathray.Parameters.multiplier1 = ModeHandler.MasochistMode ? 1 : 0.3f;

            Deathray.Apply();

            List<Vector2> laserPositions = Projectile.GetLaserControlPoints(12, drawDistance);

            FargoSoulsUtil.RenderTrail(laserPositions.ToArray(), WidthFunction, ColorFunction, Vector2.Zero, Deathray.Shader, 50, BlendState.AlphaBlend);
            return false;
        }
    }
}