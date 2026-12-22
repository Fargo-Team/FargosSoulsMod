using System;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class PhantasmalEyeShot : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.PhantasmalBolt);

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = Main.projFrames[ProjectileID.PhantasmalBolt];
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.MinionShot[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 600;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 3;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.tileCollide = false;
            Projectile.Opacity = 0f;

            Projectile.extraUpdates = 2;
        }
        public ref float Target => ref Projectile.ai[0];
        public override void AI()
        {
            if (Projectile.numUpdates == -1)
            {
                if (Projectile.localAI[1] == 0)
                    SoundEngine.PlaySound(SoundID.Item125 with { Pitch = 0.8f, Volume = 0.1f, MaxInstances = 1}, Projectile.Center);
                Projectile.localAI[1]++;
                if (Projectile.Opacity < 1f && Projectile.localAI[1] < 600)
                    Projectile.Opacity += 0.1f;

                if (Projectile.localAI[1] >= 600)
                {
                    if (Projectile.velocity.Length() > 2f)
                        Projectile.velocity *= 0.8f;

                    Projectile.Opacity -= 0.1f;
                    if (Projectile.Opacity <= 0f)
                        Projectile.Kill();
                }
            }

            int target = (int)Target;
            if (target.IsWithinBounds(Main.maxNPCs) && Main.npc[target] is NPC npc && npc.Alive() && npc.CanBeChasedBy(Projectile))
            {
                if (Projectile.Colliding(Projectile.Hitbox, npc.Hitbox) && Projectile.localAI[1] >= 10)
                {
                    Projectile.localAI[1] = 600;
                    if (Projectile.velocity.Length() < 10f)
                        Projectile.velocity = Projectile.velocity.ToRotation().ToRotationVector2() * 10f;
                }
                else if (Projectile.localAI[1] < 60 && Projectile.numHits == 0)
                {
                    float rotation = Projectile.velocity.ToRotation();
                    Vector2 vel = npc.Center - Projectile.Center;
                    float targetAngle = vel.ToRotation();
                    float angleSpd = 0.012f + MathHelper.Lerp(0f, 0.32f, Projectile.localAI[1] / 60f);
                    Projectile.velocity = new Vector2(Projectile.velocity.Length(), 0f).RotatedBy(rotation.AngleLerp(targetAngle, angleSpd));
                }
            }
            else Target = FargoSoulsUtil.FindClosestHostileNPCPrioritizingMinionFocus(Projectile, 16 * 30);

            Projectile.Animate(6);

            if (Projectile.localAI[1] > 15 && Projectile.localAI[1] < 60)
            {
                Projectile.velocity *= 1.025f;
            }

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            if (Projectile.owner == Main.myPlayer)
            {
                float opacity = MathHelper.Lerp(0.25f, 0.75f, Math.Min(Projectile.velocity.Length(), 6f) / 6f) * Projectile.Opacity;
                Vector2 scale = new(Projectile.width / 60f, Projectile.velocity.Length() / 30f);
                ParticleSpawnSettings p = new() { SpawnPosition = Projectile.Center, DrawColor = Color.Lerp(Color.Cyan, Color.LightGreen, 0.5f) * opacity, Lifetime = 5, Scale = scale, Rotation = Projectile.rotation };
                BloomParticleEmitter.SpawnFadingBloom(p, pixelated: false, fadeInRatio: 0.01f, fadeOutRatio: 0.1f);
            }
        }

        public override bool? CanDamage() => Projectile.Opacity >= 0.5f ? base.CanDamage() : false;
        public override Color? GetAlpha(Color lightColor) => new Color(200, 200, 200, 25) * Projectile.Opacity;
        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, drawPos: Projectile.Center.Floor());
            return false;
        }
    }
}
