using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Eternity
{
    public class SqueakyToyBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Eternity.SqueakyToyBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            //all attacks do one damage and make squeaky noises
            player.FargoSouls().SqueakyToy = true;
        }
    }
}