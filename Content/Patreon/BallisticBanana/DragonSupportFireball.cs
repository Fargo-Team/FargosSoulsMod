using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.BallisticBanana
{
    public class DragonSupportFireball : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.Flamelash);
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = Main.projFrames[ProjectileID.Flamelash];
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.MinionShot[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 5;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public List<int> PassedMinions = [];
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
            if (Projectile.frameCounter++ >= 4)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            }
            if (Projectile.wet || Projectile.honeyWet)
                Projectile.Kill();

            Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(5, 5), DustID.Torch, Alpha: 100, Scale: 1.6f * Projectile.scale);
            d.noGravity = true;
            d.velocity *= 2 * Projectile.scale;

            foreach (Projectile p in Main.projectile.Where(p => p.active && (p.minionSlots > 0 || p.sentry || (p.type >= 833 && p.type <= 835) || p.type == 963) && p.type != ModContent.ProjectileType<DragonSupportMinion>()))
            {
                //fuck you fuck you fuuuuuuuuck youuuuuu
                if (p.Hitbox.Intersects(Projectile.Hitbox) && !PassedMinions.Contains(p.whoAmI))
                {
                    PassedMinions.Add(p.whoAmI);
                    if (PassedMinions.Count > 3)
                        Projectile.Kill();
                    if (!Main.dedServ)
                        SoundEngine.PlaySound(SoundID.Item42 with {PitchVariance = 0.5f, MaxInstances = 5}, Projectile.Center);
                    Projectile.scale -= 0.1f;
                    FargoSoulsUtil.DustRing(Projectile.Center + ((p.Center - Projectile.Center) / 2), 8, DustID.Torch, 4, scale: 2.5f);

                    if (p.type >= ProjectileID.StormTigerTier1 && p.type <= ProjectileID.StormTigerTier3)
                    {
                        //we actually do want to buff every proj of the type here
                        foreach (Projectile g in Main.projectile.Where(g => g.active && g.type == ProjectileID.StormTigerGem && g.owner == Projectile.owner))
                        {
                            g.GetGlobalProjectile<DragonMinionGlobalProjectile>().DragonBuffTime = 360;
                            return;
                        }
                    }
                    else if (p.type == ProjectileID.AbigailMinion)
                    {
                        foreach (Projectile g in Main.projectile.Where(g => g.active && g.type == ProjectileID.AbigailMinion && g.owner == Projectile.owner))
                        {
                            g.GetGlobalProjectile<DragonMinionGlobalProjectile>().DragonBuffTime = 360;
                            return;
                        }
                    }
                    else p.GetGlobalProjectile<DragonMinionGlobalProjectile>().DragonBuffTime = 360;
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Main.rand.NextBool(2))
                target.AddBuff(BuffID.OnFire3, Main.rand.Next(60, 121));
        }

        public override Color? GetAlpha(Color lightColor) => base.GetAlpha(new(200, 200, 200, 25));

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            PassedMinions.Clear();
            SoundEngine.PlaySound(SoundID.Item10, Projectile.Center);
            for (int i = 0; i < 10; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, (0f - Projectile.velocity.X) * 0.2f, (0f - Projectile.velocity.Y) * 0.2f, 100);
                d.noGravity = true;
                d.velocity = Main.rand.NextVector2Circular(6f, 6f);
                d.scale = 1.6f;
                d.fadeIn = 1.3f;
            }
        }
    }
}