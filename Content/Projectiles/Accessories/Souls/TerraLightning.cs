using System;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class TerraLightning : CopperLightning
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.ThunderSpearShot);

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Generic;
            Projectile.scale = 2;
        }

        public override bool PreAI()
        {
            return base.PreAI();
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner.IsWithinBounds(Main.maxProjectiles)) 
            {
                if (Main.player[Projectile.owner].HasEffect<LeadEffect>())
                    target.AddBuff(ModContent.BuffType<LeadPoisonBuff>(), 60 * 5);

                if (Main.player[Projectile.owner].HasEffect<ObsidianEffect>())
                {
                    SoundEngine.PlaySound(SoundID.Item89 with { Pitch = Math.Abs(8 - Projectile.ai[2]) / 8 });
                    if (FargoSoulsUtil.HostCheck)
                    {
                        Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, Vector2.Zero,
                        ModContent.ProjectileType<ObsidianExplosion>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    }
                }
            }

            base.OnHitNPC(target, hit, damageDone);
        }

        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
        }
    }
}