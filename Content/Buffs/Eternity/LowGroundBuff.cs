using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Eternity
{
    public class LowGroundBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Eternity.LowGroundBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;

            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;

            FargoBuffSets.BuffDisplayBlacklist[Type] = true;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.FargoSouls().LowGround = true;
            if (player.grapCount > 0)
                player.RemoveAllGrapplingHooks();

            if (player.mount.Active && player.mount.CanFly())
                player.mount.Dismount(player);

            player.slowFall = false;
        }
    }
}
