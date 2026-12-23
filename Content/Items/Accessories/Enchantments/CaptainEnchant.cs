using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Items.Accessories.Souls;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class CaptainEnchant : BaseEnchant
    {
        public override void Load()
        {
            base.Load();
            On_Player.RemoveAnglerAccOptionsFromRewardPool += AnglerRewardHack_Detour;
        }
        private void AnglerRewardHack_Detour(On_Player.orig_RemoveAnglerAccOptionsFromRewardPool orig, Player self, List<int> rewards, Item duplicate)
        {
            orig(self, rewards, duplicate);
            if (duplicate.ModItem is CaptainEnchant or TrawlerSoul or DimensionSoul or EternitySoul)
            {
                rewards.Remove(ItemID.HighTestFishingLine);
                rewards.Remove(ItemID.AnglerEarring);
                rewards.Remove(ItemID.TackleBox);
                rewards.Remove(ItemID.FishingBobber);
            }
        }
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
            if (!hideVisual)
            {
                player.overrideFishingBobber = 987; //still makes it glow
                player.FargoSouls().OverrideFishingBobber = ModContent.ItemType<CaptainEnchant>();
            }
        }

        public override void UpdateVanity(Player player)
        {
            player.overrideFishingBobber = 987; //still makes it glow
            player.FargoSouls().OverrideFishingBobber = ModContent.ItemType<CaptainEnchant>();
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
