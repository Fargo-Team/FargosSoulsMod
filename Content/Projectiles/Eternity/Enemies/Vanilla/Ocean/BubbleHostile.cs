using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Ocean
{
    public class BubbleHostile : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_410";

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.Bubble);
            AIType = ProjectileID.Bubble;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.light = 0f;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Wet, 600);
        }
    }
}