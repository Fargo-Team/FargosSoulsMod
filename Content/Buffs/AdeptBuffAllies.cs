using FargowiltasSouls.Content.Items.Armor.Adept;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs
{
    public class AdeptBuffAllies : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.AdeptBuff.KEY;

        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetCritChance(DamageClass.Generic) += AdeptGlasses.CritBonusAlly;
            player.statDefense += AdeptGlasses.DefenseBonus;
        }
    }

    public class AdeptBuffUser : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.AdeptBuff.KEY;

        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.FargoSouls().FlatSummonCrit += AdeptGlasses.CritBonus;
        }
    }
}
