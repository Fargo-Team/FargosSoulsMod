using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.BallisticBanana
{
    public class DragonSupportBuff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            PatreonPlayer patronPlayer = player.GetModPlayer<PatreonPlayer>();

            if (player.ownedProjectileCounts[ModContent.ProjectileType<DragonSupportMinion>()] > 0) patronPlayer.DragonSupport = true;

            if (!patronPlayer.DragonSupport)
            {
                player.DelBuff(buffIndex);
                buffIndex--;
            }
            else player.buffTime[buffIndex] = 18000;
        }
    }
}