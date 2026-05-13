using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Placables.Furniture;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Summons
{
    public class CursedUrn : SoulsItem
    {
        public override bool IsLoadingEnabled(Mod mod) => true;
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Summons", Name);
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 5;
        }
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.rare = ItemRarityID.Blue;
            Item.maxStack = Item.CommonMaxStack;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 15;
            Item.useTime = 15;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.value = Item.sellPrice(0, 0, 50);

            Item.createTile = ModContent.TileType<CursedUrnTile>();
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemID.ClayBlock, 100)
            .AddIngredient(ItemID.FossilOre, 25)
            .AddIngredient(ItemID.Topaz, 10)
            .AddRecipeGroup("FargowiltasSouls:AnyDemoniteBar", 10)
            .AddTile(TileID.DemonAltar)
            //.DisableDecraft()
            .Register();
        }
    }
}
