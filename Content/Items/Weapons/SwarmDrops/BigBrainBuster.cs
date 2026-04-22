using Fargowiltas.Content.Items.Summons.SwarmSummons.Energizers;
using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Minions;
using FargowiltasSouls.Content.Items.Weapons.BossDrops;
using FargowiltasSouls.Content.Projectiles.Weapons.Minions;
using FargowiltasSouls.Content.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.SwarmDrops
{
    public class BigBrainBuster : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/SwarmDrops", Name);
        public override void SetStaticDefaults()
        {            
            ItemID.Sets.StaffMinionSlotsRequired[Type] = 1;           
        }

        public override void SetDefaults()
        {
            Item.damage = 200;
            Item.DamageType = DamageClass.Summon;
            Item.mana = 10;
            Item.width = 26;
            Item.height = 28;
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.knockBack = 3;
            Item.rare = ModContent.RarityType<CosmosRarity>();
            Item.UseSound = SoundID.Item44;
            Item.shoot = ModContent.ProjectileType<BigBrainProj>();
            Item.shootSpeed = 10f;
            //Item.buffType = ModContent.BuffType<BigBrainMinion>();
            //Item.buffTime = 3600;
            Item.autoReuse = true;
            Item.value = Item.sellPrice(0, 10);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.AddBuff(ModContent.BuffType<BigBrainMinionBuff>(), 2);
            Vector2 spawnPos = player.Center - Main.MouseWorld;
            StatModifier statModifier = new(1f, 1f);
            CombinedHooks.ModifyWeaponDamage(player, Item, ref statModifier);
            FargoSoulsUtil.NewSummonProjectile(source, player.Center, Vector2.Zero, type, (int)statModifier.ApplyTo(Item.damage), knockback, player.whoAmI, 0, spawnPos.ToRotation());
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<BrainStaff>()
            .AddIngredient<EnergizerBrain>()
            .AddIngredient(ItemID.LunarBar, 10)

            .AddTile<LuminiteOmniforgeTile>()

            .Register();
        }
    }
}