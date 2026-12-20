 
using FargowiltasSouls.Content.Buffs.Pets;
using FargowiltasSouls.Content.Projectiles.Pets;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Pets
{
    public class Minibrella : PetItem
    {
        public override string Texture => FargoTexture.Content.Items.Pets.Minibrella.KEY;

        public override int DefaultsTo => ItemID.QueenBeePetItem;
        public override int ProjectileType => ModContent.ProjectileType<BabyNature>();
        public override int BuffType => ModContent.BuffType<BabyNatureBuff>();
    }
}
