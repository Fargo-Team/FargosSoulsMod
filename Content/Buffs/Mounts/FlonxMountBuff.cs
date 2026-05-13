using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Mounts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Mounts
{
    public class FlonxMountBuff : ModBuff
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Buffs", "buffTemplate");
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.mount.SetMount(ModContent.MountType<FlonxMount>(), player);
            player.buffTime[buffIndex] = 10;
        }
    }
}
