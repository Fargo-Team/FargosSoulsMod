using FargowiltasSouls.Assets.Textures;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Vanity.Masks
{
    [AutoloadEquip(EquipType.Head)]
    public class LifelightMask : ModItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Vanity/Masks", Name);
        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ItemRarityID.Blue;
            Item.vanity = true;
            Item.value = Terraria.Item.sellPrice(0, 0, 75);
        }
    }
}