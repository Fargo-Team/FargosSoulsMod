using System;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class EridanusDeathray : BaseDeathray
    {
        public override string Texture => FargoTexture.Content.Projectiles.Deathrays.ShadowDeathray.KEY;
        public EridanusDeathray() : base(20, 0.7f) { }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override bool? CanDamage()
        {
            return base.CanDamage();// Projectile.scale >= 0.75f;
        }

        public override void AI()
        {
            Vector2? vector78 = null;
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            if (Projectile.localAI[0] == 0f)
            {
                SoundEngine.PlaySound(SoundID.Item91 with { Volume = 0.75f}, Projectile.Center + Projectile.velocity);
                int target = (int)Projectile.ai[1];
                if (target.IsWithinBounds(Main.maxNPCs) && Main.npc[target] is NPC npc && npc.Alive() && npc.CanBeChasedBy(Projectile))
                {
                    Vector2 pos = npc.Center + npc.velocity + Projectile.velocity * 20;
                    Projectile.velocity = Vector2.Normalize(pos - Projectile.Center);
                    Projectile.ai[2] = Projectile.Distance(pos);
                }
            }
            float num801 = 1f;
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] >= maxTime)
            {
                Projectile.Kill();
                return;
            }
            Projectile.scale = (float)Math.Sin(Projectile.localAI[0] * 3.14159274f / maxTime) * 1f * num801;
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
            //Collision.LaserScan(samplingPoint, Projectile.velocity, num806 * Projectile.scale, 3000f, array3);
            for (int i = 0; i < array3.Length; i++)
                array3[i] = 6000f;
            for (int i = 0; i < array3.Length; i++)
            {
                if (array3[i] > Projectile.ai[2])
                    array3[i] = Projectile.ai[2];
            }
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

        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {

        }

        /*public float WidthFunction(float trailInterpolant) => Projectile.width * Projectile.scale / 2;

        public static Color ColorFunction(float trailInterpolant)
        {
            Color color = Color.DarkMagenta;
            color.A = 100;
            return color;
        }
        public Vector2[] offsets = new Vector2[80];
        private static Core.WrapperShaderData<ShaderEffect.Trails.EridanusDeathray.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.hide)
                return base.PreDraw(ref lightColor);

            Vector2 laserEnd = Projectile.Center + Projectile.velocity.SafeNormalize(Vector2.UnitY) * Projectile.localAI[1] * 1.1f;

            Vector2 initialDrawPoint = Projectile.Center;
            Vector2[] baseDrawPoints = new Vector2[80];
            for (int i = 0; i < baseDrawPoints.Length; i++)
            {
                baseDrawPoints[i] = Vector2.Lerp(initialDrawPoint, laserEnd, i / (float)(baseDrawPoints.Length - 1f));
                if (offsets[i] == Vector2.Zero)
                {
                    float dif = Projectile.localAI[1] * 1.1f / baseDrawPoints.Length;
                    offsets[i] = Main.rand.NextVector2Circular(dif * 0.5f, dif * 0.5f);
                }
                baseDrawPoints[i] += offsets[i];
            }

            Shader ??= ShaderEffect.Trails.EridanusDeathray.CreateAutoloadPass();
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.laserDirection = Projectile.velocity;

            Shader.Apply();

            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Noise.CracksNoise.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            FargoSoulsUtil.RenderTrail(baseDrawPoints, WidthFunction, ColorFunction, Projectile.Size / 2, Shader.Shader, 80, blendState: BlendState.AlphaBlend);
            return base.PreDraw(ref lightColor);
        }*/
    }
}