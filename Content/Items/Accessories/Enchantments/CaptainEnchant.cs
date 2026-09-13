using Fargowiltas.Content.Items.Tiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class CaptainEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override Color nameColor => new(113, 125, 109);

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.value = 100000;
            Item.rare = ItemRarityID.Pink;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.FargoSouls().AnglerEnchant = true;
            player.FargoSouls().CaptainEnchant = true;
            player.fishingSkill += 10;

            //tackle bag
            player.accFishingLine = true;
            player.accTackleBox = true;
            player.accLavaFishing = true;

            //glowing fishing bobber
            player.accFishingBobber = true;
            player.overrideFishingBobber = 987;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AnglerEnchant>())
                .AddRecipeGroup("FargowiltasSouls:AnyMythrilBar", 30)
                .AddIngredient(ItemID.LavaproofTackleBag)
                .AddIngredient(ItemID.MasterBait, 10)
                .AddTile<EnchantedTreeSheet>()
                .Register();
        }
    }
}
