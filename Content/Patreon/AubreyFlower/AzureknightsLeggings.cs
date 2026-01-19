using FargowiltasSouls.Content.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.AubreyFlower
{
    [AutoloadEquip(EquipType.Legs)]   
    
    public class AzureknightsLeggings : PatreonModItem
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
            CreateRecipe().AddIngredient(ItemID.Silk, 6).AddIngredient(ItemID.BlueDye).AddTile(TileID.Loom).Register();
        }
    }
}
