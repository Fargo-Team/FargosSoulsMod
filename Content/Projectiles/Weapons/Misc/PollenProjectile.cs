using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Misc
{
    public class PollenProjectile : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.SentryShot[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            Vector2 destination = new(Projectile.ai[0], Projectile.ai[1]);
            if (destination == Vector2.Zero)
            {
                Vector2 newdest = Projectile.Center + Projectile.velocity * 45;
                Projectile.ai[0] = newdest.X;
                Projectile.ai[1] = newdest.Y;
            }
            float distance = Vector2.Distance(Projectile.Center, destination);

            if (Projectile.localAI[0] == 0)
            {
                if (distance < 6f)
                {
                    Projectile.Center = destination;
                    Projectile.velocity = Vector2.Zero;
                    Projectile.Resize(32, 32);
                    Projectile.localAI[0] = 1f;
                }
                else
                {
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(destination) * MathHelper.Min(4f, distance), 0.05f);
                }
            }

            float pulse = 1f + 0.15f * (float)System.Math.Sin(Main.GameUpdateCount * 0.05f + Projectile.whoAmI);
            float maxRadius = Projectile.width * 0.6f * pulse;

            for (int i = 0; i < 3; i++)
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
                Dust dust = Dust.NewDustPerfect(spawnPosition, type, spawnOffset.RotatedBy(MathHelper.PiOver2) * 0.015f, alpha, Scale: scale);
                dust.noGravity = true;
                dust.fadeIn = 0.6f;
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
                int type = Main.rand.NextBool() ? DustID.CrimsonPlants : DustID.CorruptPlants;
                Dust dust = Dust.NewDustPerfect(Projectile.Center + spawnOffset, type, spawnOffset.SafeNormalize(Vector2.UnitY) * 1.5f, alpha, default, scale);
                dust.noGravity = true;
            }
        }
    }
}