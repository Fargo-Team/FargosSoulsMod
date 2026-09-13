using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs
{
    public class MoonBowBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.MoonBowBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.FargoSouls().AttackSpeed += 0.3f;
        }
    }
}