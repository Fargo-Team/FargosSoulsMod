using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class FrostEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override Color nameColor => new(122, 189, 185);


        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Pink;
            Item.value = 150000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddEffect<FrostEffect>(Item);
            player.AddEffect<SnowEffect>(Item);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.FrostHelmet)
                .AddIngredient(ItemID.FrostBreastplate)
                .AddIngredient(ItemID.FrostLeggings)
                .AddIngredient<SnowEnchant>()
                .AddIngredient(ItemID.IceSickle)
                .AddIngredient(ItemID.IceBow)
                //frost staff
                //coolwhip
                //.AddIngredient(ItemID.BlizzardStaff);
                //.AddIngredient(ItemID.ToySled);
                //.AddIngredient(ItemID.BabyGrinchMischiefWhistle);

                .AddTile<EnchantedTreeSheet>()
                .Register();
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Generic;
            tooltipColor = null;
            scaling = null;

            //tooltip gives the maxxed charge dmg always
            int damage = SnowEffect.BaseDamage(Main.LocalPlayer, true);
            damage += (int)(damage * SnowEffect.MULT_CAP(Main.LocalPlayer)) / 2;
            return damage;
        }
    }
    public class FrostEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        public override int ToggleItemType => ModContent.ItemType<FrostEnchant>();
    }
}
