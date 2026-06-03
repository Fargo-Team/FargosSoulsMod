using Fargowiltas.Content.Items.Summons.SwarmSummons.Energizers;
using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Items.Weapons.BossDrops;
using FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops;
using FargowiltasSouls.Content.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.SwarmDrops
{
    [LegacyName("GolemTome2")]
    public class Landslide : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/SwarmDrops", Name);

        public override void SetDefaults()
        {
            Item.damage = 420;
            Item.DamageType = DamageClass.Magic;
            Item.width = 38;
            Item.height = 46;
            Item.useTime = 60;
            Item.useAnimation = 60;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2;
            Item.value = Item.sellPrice(0, 50);
            Item.rare = ModContent.RarityType<AbominableRarity>();
            Item.mana = 24;
            Item.UseSound = SoundID.Item69;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<GolemHeadProj>();
            Item.shootSpeed = 10f;
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            velocity = velocity.RotatedByRandom(MathHelper.ToRadians(15));
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<RockSlide>()
            .AddIngredient<EnergizerGolem>()
            .AddIngredient<AbomEnergy>(10)
            .AddTile<CrucibleCosmosSheet>()

            .Register();
        }
    }
}