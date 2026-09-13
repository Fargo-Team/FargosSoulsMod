using FargowiltasSouls.Assets.Textures;
using Terraria;

namespace FargowiltasSouls.Content.Projectiles.Deathrays
{
    public abstract class AbomSpecialDeathray : BaseDeathray
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Deathrays", "AbomSpecialDeathray");
        public AbomSpecialDeathray(int maxTime, int length = 3000) : base(maxTime, sheeting: TextureSheeting.Horizontal, drawDistance: length) { }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.projFrames[Projectile.type] = 11;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] % Projectile.MaxUpdates == 0)
            {
                if (++Projectile.frameCounter > 2)
                {
                    Projectile.frameCounter = 0;
                    if (++Projectile.frame >= Main.projFrames[Projectile.type])
                        Projectile.frame = 0;
                }
            }
        }
    }
}