using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Souls
{
    public class ObsidianLavaWetBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Souls.ObsidianLavaWetBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.FargoSouls().LavaWet = true;
        }
    }
}