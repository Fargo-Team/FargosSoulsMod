using System;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class EridanusMeteor : ModProjectile
    {
        public override string Texture => "FargowiltasSouls/Content/Bosses/Champions/Cosmos/CosmosMeteor";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 12;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.extraUpdates = 2;
            Projectile.timeLeft = 120 * Projectile.MaxUpdates;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Magic;
        }

        public ref float Variant => ref Projectile.ai[2];
        public override void AI()
        {
            if (Projectile.localAI[1] == 0)
                Projectile.localAI[1] = Main.rand.NextBool() ? 1 : -1;

            Projectile.rotation += Projectile.localAI[1] * MathHelper.TwoPi / 24f;

            if (++Projectile.localAI[0] % 2 == 1)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, Projectile.velocity.X, Projectile.velocity.Y);
                Main.dust[d].noGravity = true;
            }

            if (Main.rand.NextBool(6))
            {
                float rot = Main.rand.NextFloat(MathF.Tau);
                ParticleSpawnSettings p = new() { SpawnPosition = Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Velocity = -Projectile.velocity, DrawColor = Color.Gray, Lifetime = 50, Scale = new(0.6f) };
                SmokeParticleEmitter.SpawnSmoke(p, scaleChangeRate: 0.1f, rotationOffset: rot);
            }
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item89, Projectile.position);

            for (int i = 0; i < 8; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position + Projectile.velocity * 0.5f, Projectile.width, Projectile.height, DustID.Mercury, newColor: Color.RosyBrown, Scale: 1.5f);
                d.velocity *= 2;
                d.velocity -= Projectile.velocity * 0.5f;
                if (Main.rand.NextBool(3))
                {
                    d.velocity *= 0.5f;
                    d.scale *= 0.7f;
                }
                else d.noGravity = true;

                d = Dust.NewDustDirect(Projectile.position + Projectile.velocity * 0.5f, Projectile.width, Projectile.height, DustID.SolarFlare, Scale: 1.5f);
                d.velocity = Main.rand.NextVector2Circular(Projectile.width / 4f, Projectile.height / 4f);
                d.velocity += Projectile.velocity * 0.1f;
                d.noGravity = true;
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

            MeteorEnchantMeatball.DrawMeteor(Projectile, Texture, false, ref lightColor, 0.5f);
            return false;
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = (Projectile.scale - 0.6f) * Projectile.width * 5f;
            float ratio = MathF.Pow(completionRatio, 1.5f);
            return MathHelper.SmoothStep(baseWidth, 7.7f, ratio);
        }

        public static Color ColorFunction(float completionRatio)
        {
            Color color = Color.Lerp(MeteorEnchantMeatball.OrangeColor, Color.SkyBlue, completionRatio);
            float opacity = 0.4f;
            return color * opacity;
        }
    }
}