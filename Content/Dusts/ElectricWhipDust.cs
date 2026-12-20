using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Dusts
{
    public class ElectricWhipDust : ModDust
    {
        public override void OnSpawn(Dust dust)
        {
            UpdateType = DustID.TheDestroyer;
        }

        public override bool Update(Dust dust) => true;

        public override Color? GetAlpha(Dust dust, Color lightColor) => new(255, 255, 255, 0);
    }
}
