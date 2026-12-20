using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Souls
{
    public class ApprenticeEarthBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Souls.ApprenticeEarthBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Terraria.ID.BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
            Main.debuff[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.FargoSouls().ApprenticePoison = true;
        }
    }

    public class ApprenticeWillBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Souls.ApprenticeEarthBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Terraria.ID.BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
            Main.debuff[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.FargoSouls().ApprenticeWillShred = true;
        }
    }
}