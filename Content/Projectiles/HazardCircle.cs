 

namespace FargowiltasSouls.Content.Projectiles
{
    public class HazardCircle : GlowRingHollow
    {
        public override string Texture => FargoTexture.Content.Projectiles.HazardCircle.KEY;
        public override void PostAI()
        {
            Projectile.rotation += Projectile.direction * 0.02f;
        }
    }
}