using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Eternity
{
    public class HallowIlluminatedBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Eternity.HallowIlluminatedBuff.KEY;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            Main.buffNoSave[Type] = true;
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;

            FargoBuffSets.BuffDisplayBlacklist[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            base.Update(player, ref buffIndex);

            player.FargoSouls().Illuminated = true;
            player.nightVision = true;
            //Lighting.AddLight(player.Center, TorchID.Hallowed);
            if (player.Center.Y / 16 <= Main.worldSurface) //above ground, purge debuff immediately
            {
                if (player.buffTime[buffIndex] > 2)
                    player.buffTime[buffIndex] = 2;
            }
        }
    }
}