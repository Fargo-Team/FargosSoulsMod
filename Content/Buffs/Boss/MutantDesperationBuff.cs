
using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Boss
{
    public class MutantDesperationBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Boss.MutantDesperationBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
            Terraria.ID.BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;

            FargoBuffSets.BuffDisplayBlacklist[Type] = true;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.FargoSouls().MutantDesperation = true;
        }
    }
}
