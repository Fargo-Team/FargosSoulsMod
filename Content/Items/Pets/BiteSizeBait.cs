 
using FargowiltasSouls.Content.Buffs.Pets;
using FargowiltasSouls.Content.Projectiles.Pets;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Pets
{
    public class BiteSizeBait : PetItem
    {
        public override string Texture => FargoTexture.Content.Items.Pets.BiteSizeBait.KEY;

        public override int DefaultsTo => ItemID.QueenBeePetItem;
        public override int ProjectileType => ModContent.ProjectileType<BabyBaron>();
        public override int BuffType => ModContent.BuffType<BabyBaronBuff>();
    }
}
