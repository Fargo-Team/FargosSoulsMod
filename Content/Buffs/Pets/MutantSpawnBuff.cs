 
using FargowiltasSouls.Content.Projectiles.Pets;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Pets
{
    public class MutantSpawnBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Pets.MutantSpawnBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.vanityPet[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.BuffHandle_SpawnPetIfNeededAndSetTime(buffIndex, ref player.FargoSouls().MutantSpawn, ModContent.ProjectileType<MutantSpawn>());
        }
    }
}