using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class ChlorophyteEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override Color nameColor => new(36, 137, 0);

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.LightPurple;
            Item.value = 150000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.FargoSouls().ChlorophyteEnchantActive = true;
            player.AddEffect<JungleHerbEffect>(Item);
            player.AddEffect<JungleDashEffect>(Item);
            player.AddEffect<JungleSporesEffect>(Item);
            player.AddEffect<JungleDashCooldownEffect>(Item);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("FargowiltasSouls:AnyChloroHead")
                .AddIngredient(ItemID.ChlorophytePlateMail)
                .AddIngredient(ItemID.ChlorophyteGreaves)
                .AddIngredient<JungleEnchant>()
                .AddIngredient(ItemID.ChlorophytePartisan)
                .AddIngredient(ItemID.JungleRose) // replace later

                .AddTile<EnchantedTreeSheet>()
                .Register();
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Generic;
            tooltipColor = null;
            scaling = null;
            return JungleSporesEffect.BaseDamage(Main.LocalPlayer, true);
        }
    }
    public class JungleDashCooldownEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<NatureHeader>();
        public override int ToggleItemType => ModContent.ItemType<JungleEnchant>();

        public override void PostUpdateMiscEffects(Player player)
        {
            if (player.miscCounter % 4 == 3 && player.dashDelay > 0) // Reduced dash cooldown by 25%
                player.dashDelay--;
        }
    }
}
