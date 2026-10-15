using Fargowiltas.Content.Items.Tiles;
 
using FargowiltasSouls.Content.Buffs.Minions;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Projectiles.Weapons.Minions;
using FargowiltasSouls.Content.Rarities;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.SwarmDrops
{
    [LegacyName("OpticStaffEX")]

    public class OmniscienceStaff : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.SwarmDrops.OmniscienceStaff.KEY;
        public override void SetStaticDefaults()
        {
            ItemID.Sets.StaffMinionSlotsRequired[Type] = 2;
            ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 250;
            Item.mana = 10;
            Item.DamageType = DamageClass.Summon;
            Item.width = 24;
            Item.height = 24;
            Item.useAnimation = 37;
            Item.useTime = 37;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.knockBack = 3f;
            Item.UseSound = SoundID.Item82;
            Item.value = Item.sellPrice(0, 50);
            Item.rare = ModContent.RarityType<AbominableRarity>();
            Item.buffType = ModContent.BuffType<OmniscienceBuff>();
            Item.shoot = ModContent.ProjectileType<OpticRetinazer>();
            Item.shootSpeed = 10f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.AddBuff(Item.buffType, 2);
            velocity = velocity.RotatedBy(Math.PI / 2);

            StatModifier statModifier = new(1f, 1f);
            CombinedHooks.ModifyWeaponDamage(player, Item, ref statModifier);
            int finalDamage = (int)statModifier.ApplyTo(Item.damage);

            player.SpawnMinionOnCursor(source, player.whoAmI, ModContent.ProjectileType<OpticRetinazer>(), finalDamage, knockback, default, velocity);
            player.SpawnMinionOnCursor(source, player.whoAmI, ModContent.ProjectileType<OpticSpazmatism>(), finalDamage, knockback, default, -velocity);
            return false;
        }


        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemID.OpticStaff)
            .AddIngredient(ModContent.ItemType<AbomEnergy>(), 10)
            .AddIngredient(ItemID.LunarBar, 15)
            .AddTile(ModContent.TileType<CrucibleCosmosSheet>())
            .Register();
        }

    }
}