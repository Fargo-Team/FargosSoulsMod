using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Animations;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Misc
{
    public class GlaiveLightning : BaseDeathray
    {
        public override string Texture => FargoTexture.Content.Projectiles.Deathrays.DeviDeathray.KEY;

        public GlaiveLightning() : base(16, drawDistance: 1000) { }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

        }
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.ArmorPenetration = 8;
            Projectile.DamageType = DamageClass.Melee;
        }
        bool CanHit = true;
        public override bool? CanHitNPC(NPC target)
        {
            if (!CanHit)
            {
                return false;
            }
            return base.CanHitNPC(target);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            //this should inflict zapped in 1.4.5
            if (target == Main.npc[(int)Projectile.ai[1]])
                CanHit = false;
        }
        public ref float Length => ref Projectile.ai[2];
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Projectile.owner.IsWithinBounds(Main.maxPlayers) && Main.player[Projectile.owner] is Player owner)
                modifiers.CritDamage += 2 * (owner.ActualClassCrit(DamageClass.Magic) + Projectile.OriginalCritChance) / 100;
        }

        public override void AI()
        {
            if (!Main.dedServ && Projectile.soundDelay == 0)
            {
                SoundEngine.PlaySound(SoundID.DD2_LightningAuraZap with { MaxInstances = 5 }, Projectile.Center);
                Projectile.soundDelay = 9999;
            }
            Vector2? vector78 = null;
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }

            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }

            Projectile.Opacity = 1f - Projectile.localAI[0] / maxTime;

            float num801 = 0.5f;
            Projectile.localAI[0] += 1f;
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
            Projectile.position -= Projectile.velocity;

        }
        public float WidthFunction(float p)
        {
            return 2f;

        }
        public Color ColorFunction(float _)
        {
            return Color.SkyBlue;
        }

        public List<Vector2> points;
        private static Core.WrapperShaderData<ShaderEffect.Projectiles.GenericDeathray.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            if (points == null)
            {
                points = [];

                Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.Zero);
                Vector2 finish = Projectile.Center + dir * Length;
                Vector2 start = Projectile.Center;
                Vector2 perpendicular = dir.RotatedBy(MathHelper.PiOver2);

                points.Add(start);

                int segments = Math.Max((int)(Length / 10f), 4);
                float offset = 45f;

                for (int i = 1; i < segments; i++)
                {
                    float progress = (float)i / segments;

                    Vector2 point = Vector2.Lerp(start, finish, progress);
                    float offx = Easing.InOutSine(progress * 2);
                    offx = MathF.Pow(offx, 0.5f);
                    float off = offset * offx;
                    point += perpendicular * Main.rand.NextFloat(-1, 1) * off;

                    points.Add(point);
                }

                points.Add(finish);
            }

            Shader ??= ShaderEffect.Projectiles.GenericDeathray.CreateAutoloadPass();

            Main.graphics.GraphicsDevice.Textures[1] = TextureAssets.MagicPixel.Value;

            Shader.Parameters.mainColor = ColorFunction(0).ToVector3();
            Shader.Parameters.stretchAmount = 4;
            Shader.Parameters.scrollSpeed = 1f;
            Shader.Parameters.uColorFadeScaler = Projectile.Opacity;
            Shader.Parameters.useFadeIn = false;

            Shader.Apply();

            FargoSoulsUtil.RenderTrail(points.ToArray(), WidthFunction, ColorFunction, Vector2.Zero, Shader.Shader, 0, BlendState.Additive);
            return false;
        }
    }
}