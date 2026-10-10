 
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class TimberLeafStorm : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Accessories.Souls.TimberLeafStorm.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 22;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public override void SetDefaults()
        {
            AIType = ProjectileID.Bullet;
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = 1;
            Projectile.ignoreWater = false;
            Projectile.tileCollide = true;
            Projectile.alpha = 100;
        }
        public override void AI()
        {
            if (Projectile.ai[1] == 0)
            {
                Projectile.frame = Main.rand.Next(Main.projFrames[Projectile.type]);
                Projectile.ai[1] = 1;
            }

            Projectile.rotation = Projectile.velocity.ToRotation();
            if (++Projectile.frameCounter >= 2)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = ++Projectile.frame % Main.projFrames[Projectile.type];
            }
            if (Main.rand.NextBool(3))
            {
                Dust l = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GrassBlades, Alpha: 100, Scale: 0.8f);
                l.noGravity = true;
                l.velocity = Projectile.velocity * 0.5f;
            }

            if (++Projectile.ai[2] > 20)
            {
                Projectile.Opacity -= 1f / 8;
                if (Projectile.Opacity < 0.2f)
                    Projectile.Kill();
            }
        }
        public override void OnKill(int timeLeft)
        {
            Collision.HitTiles(Projectile.position + Projectile.velocity, Projectile.velocity, Projectile.width, Projectile.height);
            //SoundEngine.PlaySound(SoundID.Grass, Projectile.position);
            for (int d = 0; d < 7; d++)
            {
                Dust l = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GrassBlades, Alpha: 100, Scale: 0.8f);
                l.noGravity = true;
                l.velocity += Projectile.velocity * 0.5f;
            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            var modNPC = target.FargoSouls();
            modNPC.TimberArmorPen += 1f / 8;
            if (modNPC.TimberArmorPen > 1)
                modNPC.TimberArmorPen = 1;
        }

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 1.3f;
            return MathHelper.SmoothStep(baseWidth, 3.5f, completionRatio);
        }

        public static Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(Color.DarkGreen, Color.Transparent, completionRatio) * 0.3f;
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
    }
}
