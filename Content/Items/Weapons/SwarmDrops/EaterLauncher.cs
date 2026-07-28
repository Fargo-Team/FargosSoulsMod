using Fargowiltas.Content.Items.Summons.SwarmSummons.Energizers;
using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Weapons.BossDrops;
using FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops;
using FargowiltasSouls.Content.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.SwarmDrops
{
    public class EaterLauncher : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/SwarmDrops", Name);

        public override void SetDefaults()
        {
            Item.damage = 450;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 24;
            Item.height = 24;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 6f;
            Item.useAmmo = AmmoID.Rocket;
            Item.value = Item.sellPrice(0, 20);
            Item.rare = ModContent.RarityType<CosmosRarity>();
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<RockeaterLauncherHeld>();
            Item.shootSpeed = 24f;
            Item.channel = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.channel && player.ownedProjectileCounts[Item.shoot] < 1)
                Projectile.NewProjectile(source, position, Vector2.Zero, Item.shoot, Item.damage, knockback, player.whoAmI);
            return false;
        }

        public override bool CanConsumeAmmo(Item ammo, Player player)
        {
            return Main.rand.NextBool() && player.channel && player.ownedProjectileCounts[Item.shoot] > 0;
        }

        public override void AddRecipes()
        {
            CreateRecipe()

            .AddIngredient<Blastbiter>()
            .AddIngredient<EnergizerWorm>()
            .AddIngredient(ItemID.LunarBar, 10)

            .AddTile<LuminiteOmniforgeTile>()

            .Register();
        }
    }
}