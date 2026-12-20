using FargowiltasSouls.Core;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.DanielTheRobot
{
    public class ROBGyro : PatreonModItem
    {
        public override void SetDefaults()
        {
            Item.CloneDefaults(ItemID.ZephyrFish);
            Item.shoot = ModContent.ProjectileType<ROB>();
            Item.buffType = ModContent.BuffType<ROBBuff>();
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
            if (SoulConfig.Instance.PatreonROB)
            {
                CreateRecipe()
                .AddIngredient(ItemID.SoulofMight, 5)
                .AddRecipeGroup("IronBar", 10)
                .AddIngredient(ItemID.Wire, 5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
            }
        }
    }
}