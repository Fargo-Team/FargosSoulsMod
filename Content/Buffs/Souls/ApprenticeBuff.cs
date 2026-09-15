
using FargowiltasSouls.Content.Items.Accessories.Forces;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Souls
{
    public class ApprenticeBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Souls.ApprenticeBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            if (player.FargoSouls().ApprenticeForceList.Contains(ModContent.ItemType<CosmoForce>()))
                player.GetDamage(DamageClass.Generic) += 0.07f;
        }
    }
}