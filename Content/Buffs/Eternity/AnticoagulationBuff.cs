using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Eternity
{
    public class AnticoagulationBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Eternity.AnticoagulationBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.bleed = true;
            player.FargoSouls().Anticoagulation = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.FargoSouls().Anticoagulation = true;
        }
    }
}