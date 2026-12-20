
using FargowiltasSouls.Content.Buffs.Pets;
using FargowiltasSouls.Content.Projectiles.Pets;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Pets
{
    public class AccursedRags : PetItem
    {
        public override string Texture => FargoTexture.Content.Items.Pets.AccursedRags.KEY;

        public override int DefaultsTo => ItemID.QueenBeePetItem;
        public override int ProjectileType => ModContent.ProjectileType<AccursedSarcophagus>();
        public override int BuffType => ModContent.BuffType<AccursedSarcophagusBuff>();
    }
}