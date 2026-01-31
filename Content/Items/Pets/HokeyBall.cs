using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Pets;
using FargowiltasSouls.Content.Projectiles.Pets;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Pets
{
    public class HokeyBall : PetItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Pets", Name);

        public override int DefaultsTo => ItemID.UnluckyYarn;
        public override int ProjectileType => ModContent.ProjectileType<Nibble>();
        public override int BuffType => ModContent.BuffType<NibbleBuff>();
    }
}