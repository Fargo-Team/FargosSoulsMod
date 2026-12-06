using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.Potato
{
    public class RazorContainer : PatreonModItem
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ItemRarityID.Blue;
            Item.value = 10000;
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Melee;
            tooltipColor = null;
            scaling = null;
            return BaseDamage(Main.LocalPlayer);
        }
        public static int BaseDamage(Player player) => (int)(10 * player.ActualClassDamage(DamageClass.Melee));
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            PatreonPlayer modPlayer = player.GetModPlayer<PatreonPlayer>();
            modPlayer.RazorContainer = true;


            //spawn a blade if none exist
            if (player.ownedProjectileCounts[ModContent.ProjectileType<RazorBlade>()] < 1)
            {
                Projectile.NewProjectile(player.GetSource_Accessory(Item), player.Center, new Vector2(Main.rand.Next(-2, 2), -2), ModContent.ProjectileType<RazorBlade>(), BaseDamage(player), 2f, player.whoAmI);
            }
        }

        public override void AddRecipes()
        {
            if (SoulConfig.Instance.PatreonRazor)
            {
                CreateRecipe()
                    .AddIngredient<Planks>(10)
                    .AddRecipeGroup(RecipeGroupID.IronBar, 15)
                    .AddIngredient(ItemID.Chain, 6)
                    .AddTile(TileID.Anvils)
                    .Register();
            }
        }
    }
}
