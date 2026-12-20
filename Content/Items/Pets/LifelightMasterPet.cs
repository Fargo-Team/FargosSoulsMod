 
using FargowiltasSouls.Content.Buffs.Pets;
using FargowiltasSouls.Content.Projectiles.Pets;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Pets
{
    public class LifelightMasterPet : PetItem
    {
        public override string Texture => FargoTexture.Content.Items.Pets.LifelightMasterPet.KEY;

        public override int DefaultsTo => ItemID.QueenBeePetItem;
        public override int ProjectileType => ModContent.ProjectileType<BabyLifelight>();
        public override int BuffType => ModContent.BuffType<BabyLifelightBuff>();
    }
}