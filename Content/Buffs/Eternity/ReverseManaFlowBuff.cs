using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Eternity
{
    public class ReverseManaFlowBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Eternity.ReverseManaFlowBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = true;

            FargoBuffSets.BuffDisplayBlacklist[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.FargoSouls().ReverseManaFlow = true;
            player.GetDamage(DamageClass.Magic) /= 1.5f;
        }
    }
}