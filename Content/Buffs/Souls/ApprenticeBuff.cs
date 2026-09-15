
using FargowiltasSouls.Content.Items.Accessories.Forces;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Souls
{
    public class ApprenticeBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Souls.ApprenticeBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.FargoSouls().ApprenticeBuffActive = true;
        }
    }
}