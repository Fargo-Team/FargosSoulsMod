 
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class ShadowTendril : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.ClothiersCurse);

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 30;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            Main.projFrames[Type] = Main.projFrames[ProjectileID.ClothiersCurse];
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
            AIType = ProjectileID.Bullet;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public ref float Target => ref Projectile.ai[0];
        public ref float Side => ref Projectile.ai[1];
        public ref float Timer => ref Projectile.ai[2];
        public override void AI()
        {
            if (hitTimer > 0)
            {
                Projectile.velocity = Vector2.Zero;
                Projectile.Opacity = 0;
                hitTimer++;
                if (hitTimer > 30) // give time for trail to fade
                    Projectile.Kill();
                return;
            }

            Projectile.spriteDirection = Projectile.direction = Math.Sign(Projectile.velocity.X);
            if (Projectile.direction < 0) Projectile.rotation = (float)Math.Atan2(0f - Projectile.velocity.Y, 0f - Projectile.velocity.X);
            else Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X);

            if (++Projectile.frameCounter > 4)
            {
                if (++Projectile.frame >= Main.projFrames[Type])
                    Projectile.frame = 0;
                Projectile.frameCounter = 0;
            }


            int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, Alpha: 100, Scale: 1.5f);
            Main.dust[d].noGravity = true;
            Main.dust[d].velocity = -Projectile.velocity / 2;
            Main.dust[d].fadeIn = 0.5f;

            NPC? ValidTarget(int index) => index.IsWithinBounds(Main.maxNPCs) && Main.npc[index].Hostile() && Main.npc[index].CanBeChasedBy(Projectile) ? Main.npc[index] : null;
            var n = ValidTarget((int)Target);
            if (n == null)
            {
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    if (ValidTarget(i) is NPC nPC && nPC.Center.DistanceSQ(Projectile.Center) < 360000f)
                    {
                        n ??= nPC;
                        break;
                    }
                }
                if (n == null)
                {
                    Projectile.Kill();
                    return;
                }
            }

            if (Timer < 20)
            {
                Projectile.velocity = Projectile.velocity.RotateTowards(Projectile.DirectionTo(n.Center).ToRotation(), 0.05f);
            }
            else
            {
                Vector2 idlePosition = n.Center;
                Vector2 toIdlePosition = idlePosition - Projectile.Center;
                float distance = toIdlePosition.Length();
                float speed = 80f;
                float inertia = 6f;
                toIdlePosition.Normalize();
                toIdlePosition *= speed;
                Projectile.velocity = (Projectile.velocity * (inertia - 1f) + toIdlePosition) / inertia;
                if (distance == 0)
                    Projectile.velocity = Vector2.Zero;
                if (distance < Projectile.velocity.Length())
                    Projectile.velocity = Vector2.Normalize(Projectile.velocity) * distance;
                if (Projectile.velocity == Vector2.Zero && distance > 10)
                {
                    Projectile.velocity.X = -0.15f;
                    Projectile.velocity.Y = -0.05f;
                }
            }

            if (Timer >= 30)
                Projectile.tileCollide = true;

            Timer++;
        }

        public override void OnKill(int timeleft)
        {
            for (int num468 = 0; num468 < 20; num468++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, Alpha: 100, Scale: 2f);
                Main.dust[d].noGravity = true;
                Main.dust[d].fadeIn = 0.5f;
            }
        }
        int hitTimer = 0;
        public override bool? CanHitNPC(NPC target)
        {
            return hitTimer == 0;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 240);
            hitTimer++;
        }

        private static Core.WrapperShaderData<ShaderEffect.Trails.BlobTrail.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            Shader ??= ShaderEffect.Trails.BlobTrail.CreateAutoloadPass();
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;

            Shader.Apply();

            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Trails.FadedStreak.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            FargoSoulsUtil.RenderTrail(Projectile.oldPos, WidthFunction, ColorFunction, Projectile.Size / 2, Shader.Shader, 44);

            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 1.3f;
            return MathHelper.SmoothStep(baseWidth, 3.5f, completionRatio);
        }

        public static Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(new(94, 85, 220), Color.Transparent, completionRatio) * 0.7f;
        }
    }
}