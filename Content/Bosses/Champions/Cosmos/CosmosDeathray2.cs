using Fargowiltas.Content.NPCs;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Cosmos
{
    public class CosmosDeathray2 : BaseDeathray, IPixelatedPrimitiveRenderer
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Deathrays", "ShadowDeathray");
        public CosmosDeathray2() : base(180, drawDistance: 3600) { }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override bool? CanDamage()
        {
            return Projectile.scale >= 3f;
        }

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
            if (Projectile.localAI[0] == 0f)
            {
                SoundEngine.PlaySound(FargosSoundRegistry.Zombie104, Projectile.Center + 3000 * Projectile.velocity);
            }
            float num801 = 3f;
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] >= maxTime)
            {
                Projectile.Kill();
                return;
            }
            Projectile.scale = (float)Math.Sin(Projectile.localAI[0] * 3.14159274f / maxTime) * 5f * num801;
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
            //Collision.LaserScan(samplingPoint, Projectile.velocity, num806 * Projectile.scale, 3000f, array3);
            for (int i = 0; i < array3.Length; i++)
                array3[i] = 6000f;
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

            Projectile.position -= Projectile.velocity;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (target.type == ModContent.NPCType<Deviantt>())
                modifiers.FinalDamage *= 4;
            if (target.type == ModContent.NPCType<DeviBoss.DeviBoss>())
                modifiers.FinalDamage *= 12;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (WorldSavingSystem.EternityMode)
                target.AddBuff(ModContent.BuffType<FlamesoftheUniverseBuff>(), 120);
            target.velocity.X = target.Center.X < Projectile.Center.X ? -15f : 15f;
            target.velocity.Y = -10f;
        }

        public override bool PreDraw(ref Color lightColor) => false;

        public float WidthFunction(float trailInterpolant) => 1.1f * Projectile.width * Projectile.scale / 2;

        public static Color ColorFunction(float trailInterpolant)
        {
            Color color = Color.DarkMagenta;
            color.A = 100;
            return color;
        }
        public Vector2[] offsets = new Vector2[80];
        public void RenderPixelatedPrimitives(SpriteBatch spriteBatch)
        {
            if (Projectile.hide)
                return;

            Main.spriteBatch.UseBlendState(BlendState.AlphaBlend);

            ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.EridanusDeathray");

            Vector2 laserEnd = Projectile.Center + Projectile.velocity.SafeNormalize(Vector2.UnitY) * Projectile.localAI[1] * 1.1f;

            Vector2 initialDrawPoint = Projectile.Center;
            Vector2[] baseDrawPoints = new Vector2[80];
            for (int i = 0; i < baseDrawPoints.Length; i++)
            {
                baseDrawPoints[i] = Vector2.Lerp(initialDrawPoint, laserEnd, i / (float)(baseDrawPoints.Length - 1f));
                float dif = Projectile.localAI[1] * 1.1f / baseDrawPoints.Length;
                if (offsets[i] == Vector2.Zero)
                {
                    offsets[i] = Main.rand.NextVector2Circular(dif * 0.5f, dif * 0.5f);
                }
                Vector2 offsetDir = offsets[i] - baseDrawPoints[i];
                offsetDir.Normalize();
                Vector2 spinny = Vector2.UnitX.RotatedBy(MathF.Tau * Main.GlobalTimeWrappedHourly * 60f / 57);
                spinny *= MathF.Sin(MathF.Tau * (i % 4) * Main.GlobalTimeWrappedHourly * 60f / 67);
                baseDrawPoints[i] += offsets[i] + 0.12f * dif * spinny;
            }
            FargoSoulsUtil.SetTexture1(FargoAssets.CracksNoise.Value);

            shader.TrySetParameter("laserDirection", Projectile.velocity.SafeNormalize(Vector2.UnitY));

            PrimitiveRenderer.RenderTrail(baseDrawPoints, new(WidthFunction, ColorFunction, Pixelate: true, Shader: shader), 80);

            Main.spriteBatch.ResetToDefault();
        }
    }
}