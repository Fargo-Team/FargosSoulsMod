using System;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Will
{
    public class WillArrow : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.IchorArrow);

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 10;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.timeLeft = 600;
            Projectile.ignoreWater = true;
            CooldownSlot = ImmunityCooldownID.Bosses;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0)
            {
                Projectile.localAI[0]++;
                SoundEngine.PlaySound(SoundID.Item5 with { MaxInstances = -1 }, Projectile.Center);
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + (float)Math.PI / 2;
            Lighting.AddLight(Projectile.Center, new Vector3(1f, 1f, 0f));
            int num18 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.IchorTorch, 0f, 0f, 100);
            if (Main.rand.NextBool(2))
            {
                Main.dust[num18].noGravity = true;
                Main.dust[num18].scale *= 1.5f;
            }
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            for (int num638 = 0; num638 < 20; num638++)
            {
                int num639 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 169, 0f, 0f, 100);
                if (Main.rand.NextBool(2))
                {
                    Dust dust2 = Main.dust[num639];
                    dust2.scale *= 1.5f;
                    Main.dust[num639].noGravity = true;
                    dust2 = Main.dust[num639];
                    dust2.velocity *= 5f;
                }
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (ModeHandler.EternityMode)
            {
                FargoSoulsUtil.AddDebuffFixedDuration(target, BuffID.Ichor, 600);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}