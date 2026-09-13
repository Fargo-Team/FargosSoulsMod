using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs
{
    public class SublimationBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.SublimationBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.debuff[Type] = true;
        }
        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.FargoSouls().Sublimation = true;
            if (npc.FargoSouls().PureGazeTime >= 3)
                npc.buffTime[buffIndex] += 1;
        }
    }
}