using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Eternity
{
    public class BloodthirstyBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Eternity.BloodthirstyBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            //higher spawn rate
            player.FargoSouls().Bloodthirsty = true;
        }
    }
}