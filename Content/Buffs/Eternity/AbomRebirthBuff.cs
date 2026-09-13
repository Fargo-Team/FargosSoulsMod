using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Achievements.Gameplay;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Eternity
{
    public class AbomRebirthBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Eternity.AbomRebirthBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.FargoSouls().AbomRebirth = true;

            ReviveAchievementPlayer p = player.GetModPlayer<ReviveAchievementPlayer>();
            if (Main.CurrentFrameFlags.AnyActiveBossNPC)
                p.hasRevived = true;
        }
    }
}