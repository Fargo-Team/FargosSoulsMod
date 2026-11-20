namespace FargowiltasSouls.Content.Items.Misc
{
    public class ApprenticeBooster : Booster
    {
        public override string Texture => FargoTexture.Content.Items.Misc.ApprenticeBooster.KEY;

        public override int Frames => 4;

        public override void GrabRange(Terraria.Player player, ref int grabRange)
        {
            grabRange = (int)(grabRange * 0.4f);
        }

        public override void PickupEffect(BoosterPlayer boosterPlayer)
        {
            boosterPlayer.Player.Heal(3);
        }
    }
}