using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.NPCs.Critters;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Misc
{
    public class TopHatSquirrelCaught : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Misc", "TophatSquirrelWeapon");

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 5;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.rare = ItemRarityID.Blue;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.consumable = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.UseSound = SoundID.Item44;
            Item.maxStack = Item.CommonMaxStack;
            Item.makeNPC = (short)ModContent.NPCType<TophatSquirrelCritter>();
            Item.value = Item.sellPrice(0, 0, 5);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddRecipeGroup("FargowiltasSouls:AnySquirrel")
            .AddIngredient(ItemID.TopHat)
            .Register();

            Recipe.Create(ItemID.GrilledSquirrel, 1)
            .AddIngredient(ModContent.ItemType<TopHatSquirrelCaught>())
            .AddTile(TileID.CookingPots)
            .Register();
        }
    }
}
