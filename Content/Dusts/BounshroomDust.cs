using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Dusts
{
    internal class BounshroomDust : ModDust
    {
        public override void SetStaticDefaults()
        {
            UpdateType = DustID.PurificationPowder;
        }
        public override bool Update(Dust dust)
        {
            return true;
        }
    }
}
