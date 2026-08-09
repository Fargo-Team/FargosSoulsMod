using FargowiltasSouls.Assets.Textures;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class ShadowBolt : ModProjectile, IPixelatedPrimitiveRenderer
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.ClothiersCurse);

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 9;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            Main.projFrames[Type] = Main.projFrames[ProjectileID.ClothiersCurse];
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
            AIType = ProjectileID.Bullet;
        }
        public ref float Force => ref Projectile.ai[0];
        public ref float Side => ref Projectile.ai[1];
        public ref float Timer => ref Projectile.ai[2];
        public Vector2 BaseVelocity = Vector2.Zero;
        public override void AI()
        {
            Projectile.spriteDirection = Projectile.direction = Math.Sign(Projectile.velocity.X);
            if (Projectile.direction < 0) Projectile.rotation = (float)Math.Atan2(0f - Projectile.velocity.Y, 0f - Projectile.velocity.X);
            else Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X);

            if (++Projectile.frameCounter > 4)
            {
                if (++Projectile.frame >= Main.projFrames[Type])
                    Projectile.frame = 0;
                Projectile.frameCounter = 0;
            }

            if (BaseVelocity == Vector2.Zero)
            {
                BaseVelocity = Projectile.velocity;
            }
                

            int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, Alpha: 100, Scale: 1.5f);
            Main.dust[d].noGravity = true;
            Main.dust[d].velocity = -Projectile.velocity / 2;
            Main.dust[d].fadeIn = 0.5f;

            Projectile.velocity = BaseVelocity * (1f + Force * 0.7f) + BaseVelocity.RotatedBy(MathHelper.PiOver2 * Side) * MathF.Cos(MathHelper.TwoPi * Timer / 30) * 0.4f;
            int target = FargoSoulsUtil.FindClosestHostileNPC(Projectile.Center, 800, true, true);
            if (target != -1 && Force > 0 && Timer < 60)
            {
                NPC n = Main.npc[target];
                BaseVelocity = BaseVelocity.RotateTowards(Projectile.SafeDirectionTo(n.Center + n.velocity).ToRotation(), 0.05f);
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

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 30);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 1.2f;
            return MathHelper.SmoothStep(baseWidth, 3.5f, completionRatio);
        }

        public static Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(new(94, 85, 220), Color.Transparent, completionRatio) * 0.7f;
        }
        public void RenderPixelatedPrimitives(SpriteBatch spriteBatch)
        {
            ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.BlobTrail");
            FargoAssets.FadedStreak.Value.SetTexture1();
            PrimitiveRenderer.RenderTrail(Projectile.oldPos, new(WidthFunction, ColorFunction, _ => Projectile.Size * 0.5f, Pixelate: true, Shader: shader), 44);
        }
    }
}