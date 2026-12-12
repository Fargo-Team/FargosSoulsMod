 
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class RuneWizardStaffHostileShot : ModProjectile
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
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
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
            if (Projectile.localAI[0] == 0)
            {
                Projectile.localAI[0] = Main.rand.NextBool() ? 1 : -1;
                Projectile.localAI[2] = Main.rand.Next(6);
                Projectile.rotation = Main.rand.NextFloat(MathF.Tau);
            }
            Projectile.rotation += Projectile.localAI[0] * MathF.Tau / 70f;

            var maxSpeed = BaseVelocity;
            if (Projectile.velocity.LengthSquared() < maxSpeed * maxSpeed)
                Projectile.velocity *= 1.03f;
            else
                Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitY) * MathHelper.Clamp(Projectile.velocity.Length(), 0, maxSpeed);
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

            FargoSoulsUtil.RenderTrail(Projectile.oldPos, WidthFunction, ColorFunction, Projectile.Size / 2 + Projectile.velocity.SafeNormalize(Vector2.Zero) * Projectile.width * 0.7f, Shader.Shader, 44);


            Texture2D runes = ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/Misc/RuneWizardRunes").Value;
            int runeSprites = 6;
            int frameWidth = runes.Width / runeSprites;
            int rune = (int)Projectile.localAI[2];

            Rectangle frame = new(frameWidth * rune, 0, frameWidth, runes.Height);
            Vector2 origin = frame.Size() / 2;
            float rotation = Projectile.rotation;

            Vector2 drawPos = Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            for (int j = 0; j < 12; j++)
            {
                Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12).ToRotationVector2() * 2f * Projectile.scale;
                Color glowColor = Color.White;
                float opacity = 1f;
                glowColor *= opacity;
                float scale = Projectile.scale;
                Main.EntitySpriteDraw(runes, drawPos + afterimageOffset, frame, Projectile.GetAlpha(glowColor), rotation, origin, Projectile.scale, SpriteEffects.None, 0);
            }
            Main.spriteBatch.ResetToDefault();
            Main.EntitySpriteDraw(runes, drawPos, frame, Projectile.GetAlpha(lightColor), rotation, origin, Projectile.scale, SpriteEffects.None, 0);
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

        static Color MulticolorLerp(float interpolant, params Color[] colors)
        {
            interpolant %= 0.999f;

            int gradientStartingIndex = (int)(interpolant * colors.Length);
            float currentColorInterpolant = interpolant * colors.Length % 1f;
            Color gradientSubdivisionA = colors[gradientStartingIndex];
            Color gradientSubdivisionB = colors[(gradientStartingIndex + 1) % colors.Length];
            return Color.Lerp(gradientSubdivisionA, gradientSubdivisionB, currentColorInterpolant);
        }
        public static Color ColorFunction(float completionRatio)
        {
            Color color = MulticolorLerp(Math.Abs(completionRatio - 2f * Main.GlobalTimeWrappedHourly) % 1, Colors);
            return Color.Lerp(color, Color.Transparent, completionRatio) * 0.7f;
        }
    }
}