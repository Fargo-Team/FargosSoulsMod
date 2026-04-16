using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Challengers
{
    public abstract class Skewer : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Misc", Name);

        public override void SetDefaults()
        {
            Item.damage = 26;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.shootSpeed = 1f;
            Item.knockBack = 6f;
            Item.width = 34;
            Item.height = 42;
            Item.rare = ItemRarityID.Green;
            //Item.UseSound = SoundID.Item1;
            
            Item.value = Item.sellPrice(0, 0, 40);
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.useTurn = false;
            Item.DamageType = DamageClass.Melee;
            Item.autoReuse = true;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            return player.ownedProjectileCounts[Item.shoot] < 1;
        }
    }
    public class TungstenSkewer : Skewer
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.shoot = ModContent.ProjectileType<TungstenSkewerProj>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemID.TungstenBar, 10)
            .AddIngredient(ItemID.Sapphire, 1)
            .AddIngredient(ModContent.ItemType<LivingWoodPlanks>(), 15)
            .AddIngredient(ItemID.Chain, 15)
            .AddTile(TileID.Anvils)
            .Register();

        }
    }
    public class SilverSkewer : Skewer
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.shoot = ModContent.ProjectileType<SilverSkewerProj>();
        }
        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemID.SilverBar, 10)
            .AddIngredient(ItemID.Sapphire, 1)
            .AddIngredient(ModContent.ItemType<LivingWoodPlanks>(), 15)
            .AddIngredient(ItemID.Chain, 15)
            .AddTile(TileID.Anvils)
            .Register();

        }
    }
}