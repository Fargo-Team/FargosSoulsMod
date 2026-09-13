using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Boss
{
    public class AbomFangBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Boss.AbomFangBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Terraria.ID.BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            //player.ichor = true;
            //player.onFire2 = true;
            player.electrified = true;
            player.moonLeech = true;
        }
    }
}
