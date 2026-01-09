using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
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
            Item.shoot = ModContent.ProjectileType<Dingo>();
            Item.buffType = ModContent.BuffType<TigerFoodBuff>();
        }

        public override void UseStyle(Player player, Rectangle heldItemFrame)
        {
            base.UseStyle(player, heldItemFrame);
            if (player.whoAmI == Main.myPlayer && player.itemTime == 0)
            {
                player.AddBuff(Item.buffType, 3600, true);
            }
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