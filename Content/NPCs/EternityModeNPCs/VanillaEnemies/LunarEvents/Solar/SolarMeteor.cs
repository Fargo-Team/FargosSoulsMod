using FargowiltasSouls.Content.Bosses.Champions.Cosmos;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Solar
{
    public class SolarMeteor : CosmosMeteor
    {
        bool spawned = false;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 48;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public override string Texture => "FargowiltasSouls/Content/Bosses/Champions/Cosmos/CosmosMeteor";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.tileCollide = true;
            CooldownSlot = ImmunityCooldownID.General;
        }

        public override void AI()
        {
            base.AI();

        }
        public override void PostAI()
        {
            base.PostAI();
            Projectile.velocity = (Vector2.UnitX * Projectile.ai[1]) + (Vector2.UnitY * Projectile.ai[2]);
            Projectile.rotation += (float)Math.PI / 15;
            if (Projectile.alpha > 0)
            {
                Projectile.alpha -= 15;
            }
            else
            {
                Projectile.alpha = 0;
            }
        }

        public override void OnKill(int timeLeft) //vanilla explosion code echhhhhhhhhhh
        {
            base.OnKill(timeLeft);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (WorldSavingSystem.EternityMode)
                target.AddBuff(BuffID.BrokenArmor, 300);
            target.AddBuff(BuffID.OnFire, 300);
            Projectile.timeLeft = 0;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return base.GetAlpha(lightColor);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            return base.PreDraw(ref lightColor);
        }
    }
}