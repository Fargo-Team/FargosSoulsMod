using FargowiltasSouls.Content.Bosses.Champions.Timber;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.Bosses.TrojanSquirrel
{
    public class TrojanAcorn : TimberAcorn
    {
        public override string Texture => "FargowiltasSouls/Content/Bosses/TrojanSquirrel/TrojanAcorn";

        public override void SetStaticDefaults()
        {

        }

        public override void SetDefaults()
        {
            base.SetDefaults();

            Projectile.tileCollide = true;
            CooldownSlot = ImmunityCooldownID.General;
            Projectile.light = 1;
            Projectile.width = Projectile.height = 32;
        }

        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
        }
    }
}