using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Vanity.Masks
{
    [AutoloadEquip(EquipType.Head)]
    public class BaronMask : ModItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Vanity/Masks", Name);
        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.Blue;
            Item.vanity = true;
            Item.value = Item.sellPrice(0, 0, 75);
        }
    }
}