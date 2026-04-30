using FargowiltasSouls.Assets.Textures;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs
{
    internal class AdeptBuff : ModBuff
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Buffs", "buffTemplate");

        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.FargoSouls().SummonCrits = true;
            player.GetCritChance(DamageClass.Generic) += 10;
            player.statDefense += 5;
        }
    }
}
