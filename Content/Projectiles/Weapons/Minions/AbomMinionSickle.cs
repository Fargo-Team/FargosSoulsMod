using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Content.Bosses.AbomBoss;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class AbomMinionSickle : AbomSickle3
    {
        public override string Texture => "FargowiltasSouls/Content/Bosses/AbomBoss/AbomSickle";

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            ProjectileID.Sets.MinionShot[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();

            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;

            Projectile.timeLeft = 60;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 5;

            Projectile.penetrate = 2;

            CooldownSlot = ImmunityCooldownID.General;
        }

        public override void AI()
        {
            base.AI();

            const int aislotHomingCooldown = 2;
            const int homingDelay = 10;
            const float desiredFlySpeedInPixelsPerFrame = 30;
            const float amountOfFramesToLerpBy = 4; // minimum of 1, please keep in full numbers even though it's a float!

            Projectile.ai[aislotHomingCooldown]++;
            if (Projectile.ai[aislotHomingCooldown] > homingDelay)
            {
                Projectile.ai[aislotHomingCooldown] = homingDelay; //cap this value 

                NPC n = FargoSoulsUtil.NPCExists(Projectile.ai[0]);
                if (n.Alive())
                {
                    Vector2 desiredVelocity = Projectile.SafeDirectionTo(n.Center) * desiredFlySpeedInPixelsPerFrame;
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 1f / amountOfFramesToLerpBy);
                }
                else
                {
                    Projectile.ai[0] = -1;
                }
            }
        }

        public override bool? CanDamage() => Projectile.ai[2] >= 10 ? base.CanDamage() : false;

        public override void OnHitPlayer(Player target, Player.HurtInfo info) { }

        public override void OnKill(int timeLeft)
        {
            Color yeller = Color.Yellow;
            for (int i = 0; i < 2; i++)
            {
                SparkParticleEmitter.SpawnSparkWithBloom(new()
                {
                    SpawnPosition = Projectile.Center,
                    Velocity = Projectile.velocity / 5 + Main.rand.NextVector2CircularEdge(6, 6) * Main.rand.NextFloat(0.4f, 0.7f),
                    DrawColor = yeller,
                    Scale = new(Main.rand.NextFloat(0.6f, 1f)),
                    Lifetime = 50
                }, Color.White);
            }
        }
    }
}
