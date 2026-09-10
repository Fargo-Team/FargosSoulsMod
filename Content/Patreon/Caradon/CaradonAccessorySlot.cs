using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon
{
    public class CaradonAccessorySlot : ModAccessorySlot
    {
        public override bool HasEquipmentLoadoutSupport => true;

        public override bool IsVisibleWhenNotEnabled() => false;

        public override bool IsEnabled()
        {
            return Player.GetModPlayer<PatreonPlayer>().Caradon;
        }
    }
}

