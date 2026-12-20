using FargowiltasSouls.Content.Projectiles.Deathrays;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Stardust
{
    public class StargazerLaser : BaseDeathray
    {
        const int MaxLength = 3000;
        int Length = 10;

        public override string Texture => FargoTexture.Content.Projectiles.Deathrays.DeviDeathray.KEY;


        public StargazerLaser() : base(95, drawDistance: 3500) { }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public float FlashTime => maxTime - 20;
        public ref float NPCIndex => ref Projectile.ai[1];
        public override void AI()
        {
            var npcIndex = (int)NPCIndex;
            if (!npcIndex.IsWithinBounds(Main.maxNPCs))
            {
                Projectile.Kill();
                return;
            }
            var npc = Main.npc[npcIndex];
            if (!npc.TypeAlive(NPCID.StardustSoldier))
            {
                Projectile.Kill();
                return;
            }
            if (Projectile.localAI[0] < 45 && npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive())
            {
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.Center.DirectionTo(p.Center), 0.05f).SafeNormalize(Projectile.velocity);
            }
            Projectile.Center = npc.Center + Vector2.UnitY * 4f * npc.scale;
            Vector2? vector78 = null;
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            if (Length < MaxLength)
            {
                Length += 80;
            }
            else
                Length = MaxLength;
            float num801 = 0.25f * Length / MaxLength;
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] == FlashTime)
            {
                SoundEngine.PlaySound(SoundID.Item12, Projectile.Center);
            }
            if (Projectile.localAI[0] >= maxTime)
            {
                Projectile.Kill();
                return;
            }
            Projectile.scale = (float)Math.Sin(Projectile.localAI[0] * 3.14159274f / maxTime) * 3f * num801;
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
                array3[i] = Length;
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

        }
        public float WidthFunction(float p)
        {
            var width = Projectile.width * Projectile.scale;
            float i = 0.05f;
            if (p < i)
                width *= MathF.Pow(p / i, 0.25f);

            float dif = Math.Abs(Projectile.localAI[0] - FlashTime);
            float lerper = 1f - dif / 5;
            lerper = Math.Clamp(lerper, 0, 1);
            width = MathHelper.Lerp(width, width * 4f, lerper);

            return width;
                
        }
        public override bool? CanDamage()
        {
            if (Projectile.localAI[0] < FlashTime)
                return false;
            return base.CanDamage();
        }
        public Color ColorFunction(float _)
        {
            var color = Color.Lerp(Color.Blue, Color.Cyan, 0.5f) * (Projectile.localAI[0] >= FlashTime ? 2 : 0.5f);
            float dif = Math.Abs(Projectile.localAI[0] - FlashTime);
            float lerper = 1f - dif / 5;
            lerper = Math.Clamp(lerper, 0, 1);
            color = Color.Lerp(color, Color.White * 4, lerper);
            return color;
        }

        private static Core.WrapperShaderData<ShaderEffect.Projectiles.GenericDeathray.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            Shader ??= ShaderEffect.Projectiles.GenericDeathray.CreateAutoloadPass();

            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Trails.FadedThinGlowStreak.Asset.Value;

            Shader.Parameters.mainColor = new Color(240, 220, 240, 0).ToVector3();
            Shader.Parameters.stretchAmount = 4;
            Shader.Parameters.scrollSpeed = 1f;
            Shader.Parameters.uColorFadeScaler = 1f;
            Shader.Parameters.useFadeIn = false;

            Shader.Apply();

            Vector2 laserStart = Projectile.Center;
            Vector2 laserEnd = laserStart + Projectile.velocity.SafeNormalize(Vector2.Zero) * Length;

            List<Vector2> controlPoints = [];
            for (int i = 0; i < 12; i++)
                controlPoints.Add(Vector2.Lerp(laserStart, laserEnd, i / (float)(12 - 1f)));

            FargoSoulsUtil.RenderTrail(controlPoints.ToArray(), WidthFunction, ColorFunction, Vector2.Zero, Shader.Shader, 20, BlendState.AlphaBlend);

            return false;
        }
    }
}