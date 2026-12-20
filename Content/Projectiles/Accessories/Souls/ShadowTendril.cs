using System;
using FargowiltasSouls.Common.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class ShadowTendril : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Accessories.Souls.ShadowBolt.KEY;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;
            ProjectileID.Sets.TrailCacheLength[Type] = 30;
            ProjectileID.Sets.TrailingMode[Type] = 3;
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

            if (Projectile.velocity.Length() > 6f)
            {
                for (int i = 0; i < 2; i++)
                {
                    Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(Projectile.width / 2f, Projectile.height / 2f), DustID.Shadowflame, Alpha: 100, Scale: 0.9f);
                    d.position -= Vector2.Lerp(Vector2.Zero, Projectile.velocity, Main.rand.NextFloat());
                    d.noGravity = true;
                    d.velocity *= 0.1f;
                }
            }

            NPC? ValidTarget(int index) => index.IsWithinBounds(Main.maxNPCs) && Main.npc[index].Hostile() && Main.npc[index].CanBeChasedBy(Projectile) ? Main.npc[index] : null;
            var n = ValidTarget((int)Target);
            if (n == null)
            {
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    if (ValidTarget(i) is NPC nPC && nPC.Center.DistanceSQ(Projectile.Center) < 6400f)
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

            if (Timer < 14)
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

            Timer++;
        }

        public override void OnKill(int timeleft)
        {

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

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;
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

            FargoSoulsUtil.RenderTrail(Projectile.oldPos, WidthFunction, ColorFunction, Projectile.Size / 2, Shader.Shader, 20);

            //FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.width;
            return MathHelper.SmoothStep(baseWidth, 5f, completionRatio);
        }

        public Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(new(68, 32, 94), Color.Lerp(Color.Black, Color.DarkViolet, 0.3f), completionRatio);
        }
    }
}