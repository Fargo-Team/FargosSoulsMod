using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Dusts
{
    public class BounshroomDust : ModDust
    {
        public override void SetStaticDefaults()
        {
            UpdateType = DustID.VilePowder;
        }
        public override bool Update(Dust dust)
        {
            return true;
        }
    }
}
