 
using FargowiltasSouls.Content.Buffs.Pets;
using FargowiltasSouls.Content.Projectiles.Pets;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Pets
{
    public class SpawnSack : PetItem, IFloatingLootItem
    {
        public override string Texture => FargoTexture.Content.Items.Pets.SpawnSack.KEY;

        public override int DefaultsTo => ItemID.QueenBeePetItem;
        public override int ProjectileType => ModContent.ProjectileType<MutantSpawn>();
        public override int BuffType => ModContent.BuffType<MutantSpawnBuff>();
    }
}