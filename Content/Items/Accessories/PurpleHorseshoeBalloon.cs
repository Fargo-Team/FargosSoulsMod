using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories
{
    [AutoloadEquip(EquipType.Balloon)]
    public class PurpleHorseshoeBalloon : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Accessories.PurpleHorseshoeBalloon.KEY;

        public override void SetDefaults()
        {
            Item.height = 48;
            Item.width = 28;
            Item.accessory = true;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(0, 1, 0);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetJumpState<BounShroomInABottleJump>().Enable();
            player.GetJumpState<BounShroomInABottleJump2>().Enable();
            player.jumpBoost = true;
            player.noFallDmg = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<BounshroomInABalloon>()
                .AddIngredient(ItemID.LuckyHorseshoe)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
        public override bool ReforgePrice(ref int reforgePrice, ref bool canApplyDiscount)
        {
            reforgePrice = Item.sellPrice(0,3,0);
            return base.ReforgePrice(ref reforgePrice, ref canApplyDiscount);
        }
    }
}
