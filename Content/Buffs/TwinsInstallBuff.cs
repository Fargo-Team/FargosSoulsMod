using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs
{
    public class TwinsInstallBuff : ModBuff
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Buffs", Name);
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

            player.lifeRegen -= 6;
            player.statDefense -= 5;

            if (!player.FargoSouls().DubiousCircuitry)
            {
                if (player.buffTime[buffIndex] < 2)
                    player.buffTime[buffIndex] = 2;
            }
            
            player.FargoSouls().TwinsInstall = true;
        }
    }
}