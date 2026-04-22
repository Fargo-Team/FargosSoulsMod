using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Tiles.Furniture.Paintings;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Placables.Furniture.Paintings
{
    public class CoffinPainting : ModItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Placables/Furniture/Paintings", Name);

        public override void SetDefaults()
        {
            Item.width = 50;
            Item.height = 34;
            Item.maxStack = Item.CommonMaxStack;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 15;
            Item.consumable = true;
            Item.useTime = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.rare = ItemRarityID.Blue;
            Item.createTile = ModContent.TileType<CoffinPaintingSheet>();
        }
    }
}
