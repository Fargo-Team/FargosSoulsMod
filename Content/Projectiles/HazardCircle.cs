using FargowiltasSouls.Assets.Textures;

namespace FargowiltasSouls.Content.Projectiles
{
    public class HazardCircle : GlowRingHollow
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles", Name);
        public override void PostAI()
        {
            Projectile.rotation += Projectile.direction * 0.02f;
        }
    }
}