using Terraria.ID;

namespace FargowiltasSouls.Core.Toggler.Content
{
    public class PetHeader : Header
    {
        public override int Item => ItemID.ZephyrFish;
        public override float Priority => 3;
        public override string SortCategory => "Pets";
    }
}
