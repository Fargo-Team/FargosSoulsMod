using FargowiltasSouls.Content.Items.Weapons.Escarghost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Minions
{
    public class OrganPileBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Minions.OrganPileBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            bool hasMinion = false;
            foreach (int type in OrganPile.OrganTypes)
            {
                if (player.ownedProjectileCounts[type] > 0)
                {
                    hasMinion = true;
                    break;
                }
            }

            if (hasMinion)
            {
                player.buffTime[buffIndex] = 2;
            }
        }
    }
}
