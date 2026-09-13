
using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Eternity
{
    public class AbomCooldownBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Eternity.AbomCooldownBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            if (player.FargoSouls().AnabasisCellRevived)
                player.buffTime[buffIndex] = 2;
        }
    }
}