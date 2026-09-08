using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Misc
{
    internal class PollenProjectile : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.Opacity = 1f;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 30;
        }

        public override bool? CanDamage() => Projectile.Opacity > 0.15f ? null : false;

        public override void AI()
        {
            Vector2 destination = new(Projectile.ai[0], Projectile.ai[1]);
            float distance = Vector2.Distance(Projectile.Center, destination);

            if (Projectile.localAI[0] == 0)
            {
                if (distance < 6f)
                {
                    Projectile.Center = destination;
                    Projectile.velocity = Vector2.Zero;
                    Projectile.localAI[0] = 1f;
                }
                else
                {
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(destination) * MathHelper.Min(4f, distance), 0.05f);
                }
            }
            else
            {
                Projectile.localAI[0]++;
                if (Projectile.localAI[0] > 180)
                    Projectile.Opacity -= 0.05f;
                if (Projectile.Opacity <= 0f)
                    Projectile.Kill();
            }

            float pulse = 1f + 0.15f * (float)System.Math.Sin(Main.GameUpdateCount * 0.05f + Projectile.whoAmI);
            float maxRadius = Projectile.width * 0.6f * pulse;

            if (Main.rand.NextFloat() < Projectile.Opacity * 1.5f)
            {
                float radius = maxRadius * (float)System.Math.Sqrt(Main.rand.NextFloat());
                float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                Vector2 spawnOffset = radius * Vector2.UnitX.RotatedBy(angle);
                Vector2 spawnPosition = Projectile.Center + spawnOffset;
                float edgeBias = radius / maxRadius;
                float opacityPercent = MathHelper.Clamp(MathHelper.Lerp(100f, 25f, edgeBias) + Main.rand.NextFloat(-12f, 12f), 25f, 100f);
                int alpha = (int)((1f - opacityPercent / 100f) * 255f);
                float scale = MathHelper.Lerp(1.3f, 0.7f, edgeBias);
                int type = Main.rand.NextBool() ? DustID.CrimsonPlants : DustID.CorruptPlants;
                int dust = Dust.NewDust(spawnPosition, 0, 0, type, 0f, 0f, alpha, default, scale);
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity = spawnOffset.RotatedBy(MathHelper.PiOver2) * 0.015f;
                Main.dust[dust].fadeIn = 0.6f;
            }
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 16; i++)
            {
                float radius = Projectile.width * 0.6f * (float)System.Math.Sqrt(Main.rand.NextFloat());
                float angle = Main.rand.NextFloat(MathHelper.TwoPi);
                Vector2 spawnOffset = radius * Vector2.UnitX.RotatedBy(angle);
                float edgeBias = radius / (Projectile.width * 0.6f);
                float opacityPercent = MathHelper.Clamp(MathHelper.Lerp(100f, 25f, edgeBias) + Main.rand.NextFloat(-12f, 12f), 25f, 100f);
                int alpha = (int)((1f - opacityPercent / 100f) * 255f);
                float scale = MathHelper.Lerp(1.2f, 0.6f, edgeBias);
                int dust = Dust.NewDust(Projectile.Center + spawnOffset, 0, 0, DustID.CorruptPlants, 0f, 0f, alpha, default, scale);
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity = spawnOffset.SafeNormalize(Vector2.UnitY) * Main.rand.NextFloat(0.5f, 1.5f);
            }
        }
    }
}