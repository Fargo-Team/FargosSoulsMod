 
using FargowiltasSouls.Content.Buffs.Pets;
using FargowiltasSouls.Content.Projectiles.Pets;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Pets
{
    public class MiniTopHat : PetItem, IFloatingLootItem
    {
        public override string Texture => FargoTexture.Content.Items.Pets.MiniTopHat.KEY;

        public override int DefaultsTo => ItemID.QueenBeePetItem;
        public override int ProjectileType => ModContent.ProjectileType<Eridinis>();
        public override int BuffType => ModContent.BuffType<EridinisBuff>();
    }
}
