using Fargowiltas.Content.Items.Summons.SwarmSummons.Energizers;
using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Items.Materials;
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
    public class NukeFishron : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/SwarmDrops", Name);

        public override void SetDefaults()
        {
            Item.damage = 2000;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 24;
            Item.height = 24;
            Item.useTime = 80;
            Item.useAnimation = 80;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 7.7f;
            Item.UseSound = FargosSoundRegistry.NukeFishronFire with { Volume = 0.6f };
            Item.useAmmo = AmmoID.Rocket;
            Item.value = Item.sellPrice(0, 50);
            Item.rare = ModContent.RarityType<AbominableRarity>();
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<FishNuke>();
            Item.shootSpeed = 8f;
        }

        public override Vector2? HoldoutOffset() => new Vector2(-34, 0);

        public float RecoilTime;
        public override void UseStyle(Player player, Rectangle heldItemFrame)
        {
            if (RecoilTime >= 0)
                RecoilTime -= 0.18f;

            player.itemLocation -= new Vector2(MathHelper.Lerp(0, 12 * player.direction, RecoilTime), 0).RotatedBy(player.itemRotation);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // client only visuals i dont care!!
            for (int i = 0; i < 12; i++)
            {
                new Bubble(position - velocity + player.velocity, -velocity.RotatedByRandom(MathHelper.Pi / 8f) * Main.rand.NextFloat(0.5f, 1.2f), Main.rand.NextFloat(0.8f, 1.2f), Main.rand.Next(20, 40), rotation: Main.rand.NextFloat(MathHelper.TwoPi)).Spawn();
            }

            Projectile.NewProjectile(source, position, velocity, Item.shoot, damage, knockback, player.whoAmI, -1f, 0);
            RecoilTime = 1f;
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<FishStick>()
            .AddIngredient<EnergizerFish>()
            .AddIngredient<AbomEnergy>(10)
            .AddTile<CrucibleCosmosSheet>()

            .Register();
        }
    }
}