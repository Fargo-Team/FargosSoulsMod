
using FargowiltasSouls.Content.Projectiles.Pets;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Pets
{
    public class BabyAbomBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Pets.BabyAbomBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.vanityPet[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.BuffHandle_SpawnPetIfNeededAndSetTime(buffIndex, ref player.FargoSouls().BabyAbom, ModContent.ProjectileType<BabyAbom>());
        }
    }
}