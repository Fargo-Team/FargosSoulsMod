using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops;
using FargowiltasSouls.Content.Rarities;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.SwarmDrops
{
    [LegacyName("FleshCannon")]
    public class Regurgitator : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/SwarmDrops", Name);
        private int delay;
        private bool lastLMouse = false;

        public override void SetDefaults()
        {
            Item.damage = 130;
            Item.DamageType = DamageClass.Magic;
            Item.channel = true;
            Item.mana = 12;
            Item.width = 24;
            Item.height = 24;
            Item.useTime = 8;
            Item.useAnimation = 8;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Item.sellPrice(0, 10);
            Item.rare = ModContent.RarityType<CosmosRarity>();
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<RegurgitatorHeld>();
            Item.shootSpeed = 24f;
            Item.noUseGraphic = true;
            Item.channel = true;
        }

        public override void OnConsumeMana(Player player, int manaConsumed)
        {
            //dont consume mana on holdout spawn
            if (player.ownedProjectileCounts[Item.shoot] < 1)
                player.statMana += manaConsumed;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(null, "FleshHand")
            .AddIngredient(ModContent.Find<ModItem>("Fargowiltas", "EnergizerWall"))
            .AddIngredient(ItemID.LunarBar, 10)

            .AddTile<LuminiteOmniforgeTile>()

            .Register();
        }
    }
}