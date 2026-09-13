using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Eternity
{
    public class BleedingOutBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Eternity.BleedingOutBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.FargoSouls().BleedingOut = true;
        }
    }
}