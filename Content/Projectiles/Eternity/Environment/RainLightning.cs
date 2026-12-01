using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Environment
{
    public class RainLightning : LightningArc
    {
        public override string Texture => "Terraria/Images/Projectile_466";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Default;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.hostile = true;
        }
        int telegraphTimer;
        public int TelegraphTime => (ModeHandler.MasochistMode ? 110 : 190) * (1 + Projectile.extraUpdates);

        public bool Telegraphing => telegraphTimer >= 0 && telegraphTimer < TelegraphTime;

        public override bool PreAI()
        {
            if (Telegraphing)
            {
                Projectile.timeLeft = 300 * (Projectile.extraUpdates + 1);
                telegraphTimer++;
                if (Main.rand.NextBool(30))
                {
                    SparkParticleEmitter.SpawnSpark(new()
                    {
                        SpawnPosition = Projectile.Center + Vector2.UnitY * (900 - Main.rand.Next(30, 300)),
                        Velocity = -Vector2.UnitY.RotatedByRandom(MathHelper.PiOver2 * 0.2f) * Main.rand.NextFloat(3, 13),
                        DrawColor = Color.Cyan,
                        Scale = new(Main.rand.NextFloat(0.3f, 0.7f)),
                        Lifetime = Main.rand.Next(10, 25)
                    });
                }

                return false;
            }
            if (telegraphTimer >= TelegraphTime)
            {
                telegraphTimer = -1000;
                Projectile.velocity = -Vector2.UnitY * 14;
                return false;
            }

            int p = Player.FindClosest(Projectile.position, Projectile.width, Projectile.height);
            if (p != -1 && (Projectile.Center.Y - Main.player[p].Center.Y > -100) && !Projectile.tileCollide && Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
                Projectile.tileCollide = true;

            return base.PreAI();
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (target.townNPC)
                return;
            modifiers.SourceDamage *= 10;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Electrified, 120);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Electrified, 120);
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Main.hardMode)
            {
                SoundEngine.PlaySound(SoundID.Item62);
                if (FargoSoulsUtil.HostCheck)
                {
                    Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, Vector2.Zero,
                        ModContent.ProjectileType<RainExplosion>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                }
            }
            return base.OnTileCollide(oldVelocity);
        }
        public override bool PreDraw(ref Color lightColor) //Prevent drawing while telegraphing
        {
            if (Telegraphing)
                return false;

            return base.PreDraw(ref lightColor);
        }
        public override bool CanHitPlayer(Player target)
        {
            if (Telegraphing)
                return false;
            if (target.HasEffect<LightningImmunity>())
                return false;
            return base.CanHitPlayer(target);
        }
        public override bool? CanHitNPC(NPC target)
        {
            if (target.townNPC && Main.player.Any(p => p.Alive() && p.HasEffect<LightningImmunity>()))
                return false;
            return base.CanHitNPC(target);
        }
    }
}