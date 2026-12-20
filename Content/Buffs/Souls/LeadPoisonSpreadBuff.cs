 
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Souls
{
    public class LeadPoisonSpreadBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Souls.LeadPoisonBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.debuff[Type] = true;
            BuffID.Sets.GrantImmunityWith[Type] = [ModContent.BuffType<LeadPoisonBuff>()];
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.FargoSouls().LeadPoison = true;
        }
    }
}