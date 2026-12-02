using FargowiltasSouls.Common.Graphics.Camera;
using FargowiltasSouls.Content.Bosses.DeviBoss;
using FargowiltasSouls.Content.Buffs.Eternity;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Deathrays
{
    public class DeviBigDeathray : BaseDeathray
    {
        public override string Texture => FargoTexture.Content.Projectiles.Deathrays.DeviDeathray.KEY;

        public DeviBigDeathray() : base(180, hitboxModifier:0.8f) { }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.FargoSouls().DeletionImmuneRank = 2;
            CooldownSlot = ImmunityCooldownID.Bosses;
            
        }

        float offsetFromDevi => 25;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            //the laser is offset really far out in front of devi
            //add another thinner hitbox to fix that
            float num6 = 0f;
            Vector2 startPoint = Projectile.Center - Projectile.velocity * offsetFromDevi;
            float closeRangeHitboxWidthModifier = 0.5f;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), startPoint, startPoint + Projectile.velocity * Projectile.localAI[1], closeRangeHitboxWidthModifier * 22f * Projectile.scale * hitboxModifier, ref num6))
            {
                return true;
            }

            return base.Colliding(projHitbox, targetHitbox);
        }

        public override void AI()
        {
            if (Main.LocalPlayer.active)
                CameraSystem.StartUniversalScreenshake(6, 5);
            Vector2? vector78 = null;
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            NPC npc = FargoSoulsUtil.NPCExists(Projectile.ai[1], ModContent.NPCType<DeviBoss>());
            if (npc != null)
            {
                Projectile.Center = npc.Center + Projectile.velocity * offsetFromDevi + Main.rand.NextVector2Circular(20, 20);
            }
            else
            {
                Projectile.Kill();
                return;
            }
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            if (Projectile.localAI[0] == 0f)
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Siblings/Deviantt/DeviBigDeathray"), Projectile.Center);
            }
            float num801 = 17f;
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] >= maxTime)
            {
                Projectile.Kill();
                return;
            }
            Projectile.scale = (float)Math.Sin(Projectile.localAI[0] * 3.14159274f / maxTime) * 5f * num801;
            if (Projectile.scale > num801)
                Projectile.scale = num801;
            float num804 = Projectile.velocity.ToRotation();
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
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Ichor, 2); //lots of defense down stack to make damage calc consistent
            target.AddBuff(BuffID.WitheredArmor, 2);
            target.AddBuff(BuffID.BrokenArmor, 2);
            target.AddBuff(ModContent.BuffType<HexedBuff>(), 120);
            target.FargoSouls().HexedInflictor = Projectile.GetSourceNPC().whoAmI;
            target.AddBuff(ModContent.BuffType<DefenselessBuff>(), 60 * 10);

            target.velocity.X = 0;
            target.velocity.Y = -0.4f;
        }

        public float WidthFunction(float p)
        {
            var width = Projectile.width * Projectile.scale * 0.5f;
            float i = 0.2f;
            if (p <= i)
                width *= MathF.Pow(p / i, 0.25f);

            return width;

        }

        public static Color[] DeviColors => [new(216, 108, 224, 100), new(232, 140, 240, 100), new(224, 16, 216, 100), new(240, 220, 240, 100)];
        public static Color ColorFunction(float trailInterpolant)
        {
            float time = (float)(0.5 * (1 + Math.Sin(1.5f * Main.GlobalTimeWrappedHourly % 1)));
            float localInterpolant = (time + (1 - trailInterpolant)) / 2;
            Color color = Color.Lerp(Color.MediumVioletRed, Color.Purple, localInterpolant) * 2;
            color.A = 100;
            return color;
        }

        private static Core.WrapperShaderData<ShaderEffect.Projectiles.GenericDeathray.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            Shader ??= ShaderEffect.Projectiles.GenericDeathray.CreateAutoloadPass();

            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Trails.FadedThinGlowStreak.Asset.Value;

            Shader.Parameters.mainColor = new Color(240, 220, 240, 0).ToVector3();
            Shader.Parameters.stretchAmount = 4;
            Shader.Parameters.scrollSpeed = 3f;
            Shader.Parameters.uColorFadeScaler = 1f;
            Shader.Parameters.useFadeIn = false;
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;

            Shader.Apply();

            List<Vector2> laserPositions = Projectile.GetLaserControlPoints(24, drawDistance);

            FargoSoulsUtil.RenderTrail(laserPositions.ToArray(), WidthFunction, ColorFunction, Vector2.Zero, Shader.Shader, 60, BlendState.AlphaBlend);

            return false;
        }
    }
}