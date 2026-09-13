using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Weapons.FinalUpgrades;

namespace FargowiltasSouls.Content.Bosses.MutantBoss
{
    public class MutantSpearThrownFriendly : PenetratorThrown
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.FinalUpgrades.Penetrator.KEY;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = Terraria.ModLoader.DamageClass.Default;
        }
    }
}