using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class MinerEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override Color nameColor => new(95, 117, 151);


        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Blue;
            Item.value = 20000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            float speed = modPlayer.ForceEffect<MinerEnchant>() ? .6f : .3f;
            AddEffects(player, speed, Item);
        }

        public static void AddEffects(Player player, float pickSpeed, Item item)
        {
            player.pickSpeed -= pickSpeed;
            Item? heldItem = player.HeldItem;
            if (heldItem != null && (ItemID.Sets.IsDrill[heldItem.type] || ItemID.Sets.IsChainsaw[heldItem.type] || heldItem.type == ItemID.ChlorophyteJackhammer))
            {
                player.FargoSouls().AttackSpeed += pickSpeed;
            }
            player.nightVision = true;

            player.AddEffect<MiningSpelunk>(item);

            player.FargoSouls().MiningImmunity = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("FargowiltasSouls:MiningOrUltrabrightHelmet")
                .AddIngredient(ItemID.MiningShirt)
                .AddIngredient(ItemID.MiningPants)
                .AddIngredient(ItemID.CopperPickaxe)
                .AddIngredient(ItemID.Geode)
                .AddIngredient(ItemID.MagicLantern)

                .AddTile<EnchantedTreeSheet>()
                .Register();
        }
    }
    public class MiningSpelunk : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<WorldShaperHeader>();
        public override int ToggleItemType => ModContent.ItemType<MinerEnchant>();
        public override void PostUpdateEquips(Player player)
        {
            Lighting.AddLight(player.Center, 0.8f, 0.8f, 0);

            // ahhhh ugly ass vanilla code yes :D
            if (player.miscCounter % 10 == 0)
            {
                int tileRange = 20;
                int num798 = (int)player.Center.X / 16;
                int num799 = (int)player.Center.Y / 16;
                for (int num800 = num798 - tileRange; num800 <= num798 + tileRange; num800++)
                {
                    for (int num801 = num799 - tileRange; num801 <= num799 + tileRange; num801++)
                    {
                        if (Main.rand.NextBool(4) && new Vector2(num798 - num800, num799 - num801).Length() < (float)tileRange && num800 > 0 && num800 < Main.maxTilesX - 1 && num801 > 0 && num801 < Main.maxTilesY - 1 && Main.tile[num800, num801] != null && Main.tile[num800, num801].HasTile && Main.IsTileSpelunkable(num800, num801))
                        {
                            int num802 = Dust.NewDust(new Vector2(num800 * 16, num801 * 16), 16, 16, DustID.TreasureSparkle, 0f, 0f, 150, default, 0.3f);
                            Main.dust[num802].fadeIn = 0.75f;
                            Dust dust2 = Main.dust[num802];
                            dust2.velocity *= 0.1f;
                            Main.dust[num802].noLight = true;
                        }
                    }
                }
            }
        }
    }
}
