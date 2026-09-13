using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Eternity
{
    public class HexedBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Eternity.HexedBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.FargoSouls().Hexed = true;

            if (player.buffTime[buffIndex] < 2) // reset
                player.FargoSouls().HexedInflictor = -1;
        }

        public override bool ReApply(Player player, int time, int buffIndex)
        {
            return time > 3;
        }
    }
}