 
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs
{
    public class TwinsInstallBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.TwinsInstallBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.debuff[Type] = true;
            //Main.buffNoTimeDisplay[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            //player.onFire2 = true;
            player.ichor = true;
            if (player.lifeRegen > 0)
                player.lifeRegen = 0;
            player.lifeRegenTime = 0f;

            player.lifeRegen -= player.FargoSouls().DubiousCircuitry ? 12 : 6;
            player.statDefense -= 5;

            if (!player.HasBuff<SuperchargedBuff>())
            {
                if (player.buffTime[buffIndex] < 2)
                    player.buffTime[buffIndex] = 2;
            }
            
            player.FargoSouls().TwinsInstall = true;
        }
    }
}