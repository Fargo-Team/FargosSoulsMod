using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.AubreyFlower
{
    [AutoloadEquip(EquipType.Body)]
    public class AzureknightsChestpiece : PatreonModItem
    {
        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 14;
            Item.rare = ItemRarityID.Cyan;
            Item.vanity = true;
            Item.value = Terraria.Item.sellPrice(0, 0, 1);
        }

        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient(ItemID.Silk, 8).AddIngredient(ItemID.BlueDye).AddTile(TileID.Loom).Register();
        }
    }
}
