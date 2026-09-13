using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Mounts;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Mounts
{
    public class TrojanSquirrelMountBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Mounts.TrojanSquirrelMountBuff.KEY;
        public override bool IsLoadingEnabled(Mod mod) => false;
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.mount.SetMount(ModContent.MountType<TrojanSquirrelMount>(), player);
            player.buffTime[buffIndex] = 10;

            player.FargoSouls().SquirrelMount = true;
        }
    }
}
