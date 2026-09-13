using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Eternity
{
    public class OceanicMaulBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Eternity.OceanicMaulBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.FargoSouls().OceanicMaul = true;
            player.bleed = true;
            player.statDefense -= 10;
            player.endurance -= 0.1f;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.FargoSouls().OceanicMaul = true;
        }
    }
}