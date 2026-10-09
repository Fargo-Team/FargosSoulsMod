using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.TrojanSquirrel
{
    public class TrojanEmber : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Bosses.TrojanSquirrel.TrojanEmber.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
        }
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.timeLeft = 600;

            Projectile.Opacity = 1f;
            Projectile.light = 1;

        }
        bool Damaging = false;
        public override void AI()
        {
            if (!Damaging && Projectile.velocity.Y > 0)
            {
                Damaging = true;
                Projectile.netUpdate = true;
            }
            if (Damaging)
            {
                Projectile.Opacity += 0.05f;
                Projectile.ai[1] += 0.03f;
                Projectile.ai[1] = MathHelper.Clamp(Projectile.ai[1], 0, 1);
                Projectile.Animate(5);
            }
            else
            {   
                if (Main.rand.NextBool(16))
                    Dust.NewDustPerfect(Projectile.Center, DustID.Torch, Main.rand.NextVector2CircularEdge(1, 1) - (Vector2.UnitY * Main.rand.NextFloat(1, 3)), 0, Scale: 1f);
            }
            


            Projectile.velocity.Y += Projectile.ai[0];
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
        }
        public override bool? CanDamage()
        {
            if (!Damaging)
                return false;
            return base.CanDamage();
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 5; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Torch, Main.rand.NextVector2CircularEdge(1, 1) - (Vector2.UnitY * Main.rand.NextFloat(1, 3)), 0, Scale: 1f);
            }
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

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Rectangle rectangle = new(Damaging ? 0 : 20, Damaging? 20 * Projectile.frame : 0, 10, 20);
            Vector2 origin = rectangle.Size() / 2f;
            Vector2 position = Projectile.Center - Main.screenPosition + new Vector2(0, Projectile.gfxOffY);

            SpriteEffects effects = SpriteEffects.None;

            Color colorToUse = Damaging ? Color.White : lightColor;
            Main.EntitySpriteDraw(texture, position, rectangle, Projectile.GetAlpha(colorToUse), Projectile.rotation, origin, Projectile.scale, effects, 0);

            float lerp = MathHelper.Lerp(1, 0, Projectile.ai[1]);
            Texture2D theForbidden = TextureAssets.Extra[ExtrasID.SharpTears].Value;
            Rectangle sparkRect = theForbidden.Frame();
            Vector2 sparkOrigin = sparkRect.Size() / 2f;

            
            Color sparkColor = Color.Orange with { A = 150 } * lerp;
            float scale = 0.75f * lerp;
            if (Damaging)
            {
                Main.EntitySpriteDraw(theForbidden, position, sparkRect, sparkColor * lerp, 0, sparkOrigin, scale, SpriteEffects.None, 0);
                Main.EntitySpriteDraw(theForbidden, position, sparkRect, sparkColor * lerp, 1.6f, sparkOrigin, scale, SpriteEffects.None, 0);
            }
            return false;
        }

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 1.3f;
            return MathHelper.SmoothStep(baseWidth, 3.5f, completionRatio);
        }

        public Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(Damaging ? Color.OrangeRed : Color.Transparent, Color.Transparent, completionRatio) * 0.7f;
        }
    }
}