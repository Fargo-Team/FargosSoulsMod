using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Souls
{
    public class NaturePoison : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.DryadsWardDebuff;
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true; 
            Main.buffNoSave[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
            BuffID.Sets.GrantImmunityWith[Type] = [BuffID.Poisoned];
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.FargoSouls().NaturePoison = true;
        }
    }

    public class ChlorophyteSpored : ModBuff
    {
        public override string Texture => "Terraria/Images/Buff_" + BuffID.DryadsWardDebuff;
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
            BuffID.Sets.GrantImmunityWith[Type] = [BuffID.Venom];
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.FargoSouls().ChlorophyteSpored = true;
        }
    }
}