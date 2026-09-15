 
using FargowiltasSouls.Content.Buffs.Eternity;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Dungeon
{
    public class SniperBulletShard : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Eternity.Enemies.Vanilla.Dungeon.SniperBulletShard.KEY;
        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.CrystalShard);
            AIType = ProjectileID.CrystalShard;
            Projectile.DamageType = DamageClass.Default;
            Projectile.friendly = false;
            Projectile.hostile = true;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<DefenselessBuff>(), 1800);
        }
    }
}