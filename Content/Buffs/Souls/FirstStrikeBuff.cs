using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Souls
{
    public class FirstStrikeBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Souls.FirstStrikeBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.buffTime[buffIndex]++;
            player.FargoSouls().FirstStrike = true;
        }
    }
}