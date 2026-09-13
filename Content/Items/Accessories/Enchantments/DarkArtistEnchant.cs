using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Projectiles.Weapons.Minions;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class DarkArtistEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override Color nameColor => new(155, 92, 176);

        public override void SafeModifyTooltips(List<TooltipLine> tooltips)
        {
            base.SafeModifyTooltips(tooltips);
            FargoSoulsPlayer localSoulsPlayer = Main.LocalPlayer.FargoSouls();
            if (localSoulsPlayer.ApprenticeForceList != null)
            {
                foreach (int force in localSoulsPlayer.ApprenticeForceList)
                {
                    ModItem forceItem = ContentSamples.ItemsByType[force].ModItem;
                    tooltips.Add(new TooltipLine(forceItem.Mod, "apprenticeforce", $"[i:{forceItem.Item.type}]: {Language.GetTextValue($"Mods.FargowiltasSouls.Items.{forceItem.Name}.ApprenticeEffect")}"));
                }
            }
        }

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Yellow;
            Item.value = 250000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            modPlayer.ApprenticeEnchantActive = true;
            modPlayer.DarkArtistEnchantActive = true;
            player.AddEffect<ApprenticeSupport>(Item);
            player.AddEffect<DarkArtistMinion>(Item);
        }


        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ApprenticeAltHead)
                .AddIngredient(ItemID.ApprenticeAltShirt)
                .AddIngredient(ItemID.ApprenticeAltPants)
                .AddIngredient<ApprenticeEnchant>()
                .AddIngredient(ItemID.DD2FlameburstTowerT3Popper)
                //.AddIngredient(ItemID.ShadowbeamStaff);
                .AddIngredient(ItemID.InfernoFork)
                //Razorpine
                //staff of earth

                .AddTile<EnchantedTreeSheet>()
                .Register();
        }

        public static int BaseDamage(Player player) => FargoSoulsUtil.HighestDamageTypeScaling(player, 300);

        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Generic;
            tooltipColor = null;
            scaling = null;
            return BaseDamage(Main.LocalPlayer);
        }
    }
    public class DarkArtistMinion : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<ShadowHeader>();
        public override int ToggleItemType => ModContent.ItemType<DarkArtistEnchant>();
        public override bool MinionEffect => true;
        public override void PostUpdateEquips(Player player)
        {
        }
    }
}
