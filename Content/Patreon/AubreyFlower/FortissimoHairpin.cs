using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.AubreyFlower
{
    [AutoloadEquip(EquipType.Head)]   
    
    public class FortissimoHairpin : PatreonModItem
    {
        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 14;
            Item.rare = ItemRarityID.Cyan;
            Item.vanity = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient(ItemID.Silk, 5).AddIngredient(ItemID.YellowDye).AddTile(TileID.Loom).Register();
        }
    }
}
