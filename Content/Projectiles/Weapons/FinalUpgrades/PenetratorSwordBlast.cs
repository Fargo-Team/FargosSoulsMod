using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Dusts;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.MoonLord;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.FinalUpgrades
{
    public class PenetratorSwordBlast : MoonLordSunBlast
    {
        public override string Texture => "Terraria/Images/Projectile_645";

        public override void SetDefaults()
        {
            base.SetDefaults();

            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Melee;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<CurseoftheMoonBuff>(), 600);
            target.immune[Projectile.owner] = 1;
        }

        public override void OnKill(int timeLeft)
        {
            //overrides EarthChainBlast OnKill
            MutantDust.ExplosionDust(5, Projectile.position, Projectile.width, Projectile.height, 1.5f, secondLoop: false);
        }
    }
}

