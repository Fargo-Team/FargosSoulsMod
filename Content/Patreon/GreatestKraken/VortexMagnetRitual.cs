using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.GreatestKraken
{
    public class VortexMagnetRitual : PatreonModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 144;
            Item.DamageType = DamageClass.Magic;
            Item.useTime = 16;
            Item.useAnimation = 16;
            Item.knockBack = 4f;
            Item.mana = 15;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.autoReuse = true;
            Item.noMelee = true;
            Item.shoot = ModContent.ProjectileType<VortexRitualProj>();
            Item.shootSpeed = 12f;
            Item.channel = true;

            Item.width = 28;
            Item.height = 30;
            Item.value = Item.sellPrice(0, 12);
            Item.rare = ModContent.RarityType<CosmosRarity>();
            Item.UseSound = SoundID.Item21;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            //initial spawn
            if (player.ownedProjectileCounts[ModContent.ProjectileType<VortexRitualProj>()] <= 0)
            {
                Vector2 mouse = Main.MouseWorld;
                Projectile.NewProjectile(source, mouse, Vector2.Zero, ModContent.ProjectileType<VortexRitualProj>(), damage, knockback, player.whoAmI, 0, 300);

                //some funny dust
            }

            return false;
        }

        public override void AddRecipes()
        {
            if (SoulConfig.Instance.PatreonVortex)
            {
                CreateRecipe()
                .AddIngredient(ItemID.MagnetSphere)
                .AddIngredient(ItemID.FragmentVortex, 35)
                .AddIngredient(ItemID.LunarBar, 5)
                .AddIngredient<CelestialRune>()
                .AddTile<LuminiteOmniforgeTile>()
                .Register();
            }
        }
    }
}
