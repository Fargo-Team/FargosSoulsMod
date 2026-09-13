using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Eternity
{
    public class RefreshedBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Eternity.RefreshedBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.FargoSouls().WingTimeModifier += 0.5f;
            player.hasMagiluminescence = true;
            player.frogLegJumpBoost = true;
        }
    }
}