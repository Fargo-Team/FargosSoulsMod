using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Dusts
{
    internal class ZephyrusDust : ModDust
    {
        //this is just rainbow cloud dust from 1.4.5, can delete this file post 1.4.5 port
        public override void SetStaticDefaults()
        {
            UpdateType = DustID.Cloud;
        }
        public override bool Update(Dust dust)
        {
            return true;
        }
    }
}
