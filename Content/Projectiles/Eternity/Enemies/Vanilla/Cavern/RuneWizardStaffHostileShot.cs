using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Misc;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using static log4net.Appender.ColoredConsoleAppender;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class RuneWizardStaffHostileShot : ModProjectile, IPixelatedPrimitiveRenderer
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 14;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 11;
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
            AIType = ProjectileID.Bullet;

        }
        public ref float BaseVelocity => ref Projectile.ai[2];
        public override void AI()
        {
            if (BaseVelocity == 0)
            {
                BaseVelocity = Projectile.velocity.Length();
                Projectile.velocity = Vector2.Normalize(Projectile.velocity) * 4;
            }
            if (hitTimer > 0)
            {
                Projectile.velocity *= 0.6f;
                Projectile.Opacity = 0;
                hitTimer++;
                if (hitTimer > 30) // give time for trail to fade
                    Projectile.Kill();
                return;
            }

            Lighting.AddLight(Projectile.Center, TorchID.Orange);
            Projectile.spriteDirection = Projectile.direction = Math.Sign(Projectile.velocity.X);
            if (Projectile.direction < 0) Projectile.rotation = (float)Math.Atan2(0f - Projectile.velocity.Y, 0f - Projectile.velocity.X);
            else Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X);

            var maxSpeed = BaseVelocity;
            if (Projectile.velocity.LengthSquared() < maxSpeed * maxSpeed)
                Projectile.velocity *= 1.03f;
            else
                Projectile.velocity = Projectile.velocity.ClampLength(0, maxSpeed);
        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = true;
            return true;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            hitTimer++;

            Projectile.velocity *= 0;
            return false;
        }
        public override void OnKill(int timeleft)
        {
            // run in OnHitNPC instead
        }
        int hitTimer = 0;
        public override bool CanHitPlayer(Player target)
        {
            return hitTimer == 0;
        }
        public override bool? CanHitNPC(NPC target)
        {
            return hitTimer == 0 ? base.CanHitNPC(target) : false;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            hitTimer++;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            hitTimer++;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            //FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
        public float WidthFunction(float completionRatio)
        {
            float width = hitTimer > 0 ? Math.Min(Projectile.width * 1.3f, Projectile.velocity.Length() * 2) : Projectile.width * 1.3f;
            float baseWidth = Projectile.scale * width;
            float threshold = 0.1f;
            if (completionRatio < threshold)
            {

                return MathHelper.SmoothStep(3.5f, baseWidth, completionRatio / 0.1f);
            }
            completionRatio = (completionRatio - threshold) / (1 - threshold);
            return MathHelper.SmoothStep(baseWidth, 0f, completionRatio);
        }
        public static readonly Color blackColor = new(23, 26, 76);
        public static readonly Color[] Colors = [Color.Yellow, Color.Red, Color.Orange];
        public static Color ColorFunction(float completionRatio)
        {
            Color color = LumUtils.MulticolorLerp(Math.Abs(completionRatio - 2f * Main.GlobalTimeWrappedHourly) % 1, Colors);
            return Color.Lerp(color, Color.Transparent, completionRatio) * 0.7f;
        }
        public void RenderPixelatedPrimitives(SpriteBatch spriteBatch)
        {
            ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.BlobTrail");
            shader.TrySetParameter("baseColor", blackColor);
            FargoAssets.FadedStreak.Value.SetTexture1();
            Vector2[] oldPos = (Vector2[])Projectile.oldPos.Clone();
            for (int i = 0; i < oldPos.Length; i++)
            {
                if (oldPos[i] != Vector2.Zero)
                    oldPos[i] += Projectile.velocity.SafeNormalize(Vector2.Zero) * Projectile.width * 0.7f;
            }
                
            PrimitiveRenderer.RenderTrail(oldPos, new(WidthFunction, ColorFunction, _ => Projectile.Size * 0.5f, Pixelate: true, Shader: shader), 44);
        }
    }
}