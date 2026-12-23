using Fargowiltas.Content.Items.Tiles;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class AnglerEnchant : BaseEnchant
    {
        public override void Load()
        {
            base.Load();
            On_Player.RemoveAnglerAccOptionsFromRewardPool += AnglerRewardHack_Detour;
        }
        private void AnglerRewardHack_Detour(On_Player.orig_RemoveAnglerAccOptionsFromRewardPool orig, Player self, List<int> rewards, Item duplicate)
        {
            orig(self, rewards, duplicate);
            if (duplicate.type == ModContent.ItemType<AnglerEnchant>())
            {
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
            Item.rare = ItemRarityID.Blue;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.FargoSouls().AnglerEnchant = true;
            player.fishingSkill += 10;

            //glowing fishing bobber
            player.accFishingBobber = true;
            if (!hideVisual)
            {
                player.overrideFishingBobber = 987; //still makes it glow
                player.FargoSouls().OverrideFishingBobber = ModContent.ItemType<AnglerEnchant>();
            }
        }

        public override void UpdateVanity(Player player)
        {
            player.FargoSouls().OverrideFishingBobber = ModContent.ItemType<AnglerEnchant>();
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.AnglerHat)
                .AddIngredient(ItemID.AnglerVest)
                .AddIngredient(ItemID.AnglerPants)
                .AddIngredient(ItemID.FishingBobberGlowingStar)
                .AddIngredient(ItemID.Goldfish)
                .AddIngredient(ItemID.FiberglassFishingPole)
                .AddTile<EnchantedTreeSheet>()
                .Register();
        }
    }
}
