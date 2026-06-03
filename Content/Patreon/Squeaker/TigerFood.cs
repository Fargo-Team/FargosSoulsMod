using FargowiltasSouls.Core;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.Squeaker
{
    public class TigerFood : PatreonModItem
    {
        public override void SetDefaults()
        {
            Item.CloneDefaults(ItemID.DogWhistle);
            Item.shoot = ModContent.ProjectileType<Rambo>();
            Item.buffType = ModContent.BuffType<TigerFoodBuff>();
            Item.value = Item.sellPrice(0, 10);
        }

        public override bool? UseItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
            {
                player.AddBuff(Item.buffType, 3600);
            }
            return true;
        }

        public override void AddRecipes()
        {
            if (SoulConfig.Instance.PatreonDogs)
            {
                CreateRecipe()
                .AddIngredient(ItemID.ArtisanLoaf)
                .AddIngredient(ItemID.GrilledSquirrel)
                .Register();
            }
        }
    }
}