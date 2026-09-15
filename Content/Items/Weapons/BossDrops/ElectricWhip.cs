 
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.BossDrops
{
    public class ElectricWhip : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.BossDrops.ElectricWhip.KEY;
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<DestroyerGun>();
        }
        public override void SetDefaults()
        {
            Item.DefaultToWhip(ModContent.ProjectileType<ElectricWhipProj>(), 69, 2, 10, 35);
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(0, 5);
        }

        public override bool MeleePrefix() => true;
    }
}
