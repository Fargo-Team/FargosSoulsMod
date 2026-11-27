using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles
{
    public class Explosion : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Explosion.KEY;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 500;
            Projectile.height = 500;
            Projectile.aiStyle = 0;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic; //cringe
            Projectile.penetrate = -1;
            Projectile.timeLeft = 2;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 1;
            AIType = ProjectileID.Bullet;

            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 10;

            Projectile.FargoSouls().DeletionImmuneRank = 2;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Main.player[Projectile.owner].FargoSouls().LihzahrdTreasureBoxItem != null)
                target.AddBuff(BuffID.OnFire3, 600);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            SoundEngine.PlaySound(SoundID.Item89, Projectile.Center);
            SoundEngine.PlaySound(SoundID.DD2_OgreGroundPound, Projectile.Center);

            SoundEngine.PlaySound(new SoundStyle("Fargowiltas/Assets/Sounds/CityBusterExplosion") with { Pitch = 1f, Volume = 0.4f}, Projectile.Center);

            Projectile.position.X = Projectile.position.X + Projectile.width / 2f;
            Projectile.position.Y = Projectile.position.Y + Projectile.height / 2f;
            Projectile.position.X = Projectile.position.X - Projectile.width / 2f;
            Projectile.position.Y = Projectile.position.Y - Projectile.height / 2f;

            int max = 4;
            for (int i = 0; i < max; i++)
            {
                float rot = i * MathHelper.Pi / max;

                SparkParticleEmitter.SpawnSpark(new()
                {
                    SpawnPosition = Projectile.Center,
                    Velocity = rot.ToRotationVector2() * 0.01f,
                    DrawColor = Color.OrangeRed,
                    Scale = new(5f),
                    Lifetime = 30
                });
            }

            new AlphaBloomParticle(Projectile.Center, Vector2.Zero, Color.Yellow, Vector2.One * 15f, Vector2.Zero, 30).Spawn();

            for (int i = 0; i < 200; i++)
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.SolarFlare, Scale: 2f);
                d.noGravity = true;
                d.velocity = Main.rand.NextVector2CircularEdge(30, 30) * Main.rand.NextFloat(0.6f, 1f);
                d.customData = 0;
            }
        }
    }
}