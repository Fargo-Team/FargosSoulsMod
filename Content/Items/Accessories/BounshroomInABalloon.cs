 
using FargowiltasSouls.Content.Items.Materials;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories
{
    [AutoloadEquip(EquipType.Balloon)]
    public class BounshroomInABalloon : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Accessories.BounshroomInABalloon.KEY;

        public override void SetDefaults()
        {
            Item.height = 28;
            Item.width = 22;
            Item.accessory = true;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(0, 0, 1);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetJumpState<BounShroomInABottleJump>().Enable();
            player.GetJumpState<BounShroomInABottleJump2>().Enable();
            player.jumpBoost = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<BounshroomInABottle>()
                .AddIngredient(ItemID.ShinyRedBalloon)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
    }
}
