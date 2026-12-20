 
using FargowiltasSouls.Content.Buffs.Pets;
using FargowiltasSouls.Content.Projectiles.Pets;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Pets
{
    public class HokeyBall : PetItem
    {
        public override string Texture => FargoTexture.Content.Items.Pets.HokeyBall.KEY;

        public override int DefaultsTo => ItemID.UnluckyYarn;
        public override int ProjectileType => ModContent.ProjectileType<Nibble>();
        public override int BuffType => ModContent.BuffType<NibbleBuff>();
    }
}