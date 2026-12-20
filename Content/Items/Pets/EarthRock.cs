 
using FargowiltasSouls.Content.Buffs.Pets;
using FargowiltasSouls.Content.Projectiles.Pets;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Pets
{
    public class EarthRock : PetItem
    {
        public override string Texture => FargoTexture.Content.Items.Pets.EarthRock.KEY;

        public override int DefaultsTo => ItemID.QueenBeePetItem;
        public override int ProjectileType => ModContent.ProjectileType<BabyEarth>();
        public override int BuffType => ModContent.BuffType<BabyEarthBuff>();
    }
}
