using Fargowiltas.Content.Items.Summons.SwarmSummons.Energizers;
using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Items.Weapons.BossDrops;
using FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops;
using FargowiltasSouls.Content.Rarities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.SwarmDrops
{
    public class GeminiGlaives : SoulsItem
    {
        #region Balancing

        public static class RetiglaiveData
        {
            public static int ID => ModContent.ProjectileType<Retiglaive>();
            public static int SpeedMultiplier => 2;     // All other values should automatically account for this
            public static float ThrowVelocity => 55 / SpeedMultiplier;
            public static int ReturnTime => 50;
            public static int BaseDamage => 300;
            public static float EmpoweredShotMultiplier => 0.8f;
            public static int UseTime => 60;
            public static float Knockback => 3;
            public static int OrbitingGlaiveCount => 5;
            public static int OrbitTime => 420;
            public static int OrbitDistance => 125;
            public static int FireballFireRate => 40;
        }

        public static class SpazmaglaiveData
        {
            public static int ID => ModContent.ProjectileType<Spazmaglaive>();
            public static int SpeedMultiplier => 2;     // All other values should automatically account for this
            public static int BaseDamage => 300;
            public static float EmpoweredDamageMultiplier => 1f;
            public static float ThrowVelocity => 70 / SpeedMultiplier;
            public static int ReturnTime => 60;
            public static int UseTime => 60;
            public static float Knockback => 3;
            public static int RendTime => 90;
            public static float EmpoweredRendTimeMultiplier => 1.5f;
            public static int ImmunityFrames => 15;
        }

        #endregion

        public override string Texture => FargoTexture.Content.Items.Weapons.SwarmDrops.GeminiGlaives.KEY;
        public override void SetStaticDefaults() => ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        public override bool AltFunctionUse(Player player) => true;

        public override void SetDefaults()
        {
            Item.damage = RetiglaiveData.BaseDamage;
            Item.DamageType = DamageClass.Melee;
            Item.width = 30;
            Item.height = 30;
            Item.useTime = RetiglaiveData.UseTime;
            Item.useAnimation = RetiglaiveData.UseTime;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = RetiglaiveData.Knockback;
            Item.value = Item.sellPrice(0, 50);
            Item.rare = ModContent.RarityType<AbominableRarity>();
            Item.shootSpeed = RetiglaiveData.ThrowVelocity;
            Item.shoot = RetiglaiveData.ID;
            Item.UseSound = FargosSoundRegistry.GeminiReti with { Volume = 0.7f};
            Item.autoReuse = true;
        }

        // public override LocalizedText Tooltip => smth;

        public override bool CanUseItem(Player player)
        {
            Item.useTime = Item.useAnimation = player.altFunctionUse != ItemAlternativeFunctionID.ActivatedAndUsed ? RetiglaiveData.UseTime : SpazmaglaiveData.UseTime;
            Item.UseSound = player.altFunctionUse != ItemAlternativeFunctionID.ActivatedAndUsed ? FargosSoundRegistry.GeminiReti with { Volume = 0.7f } : FargosSoundRegistry.GeminiSpaz with { Volume = 0.7f };
            Item.useStyle = player.altFunctionUse != ItemAlternativeFunctionID.ActivatedAndUsed && player.ownedProjectileCounts[RetiglaiveData.ID] >= 5 ? ItemUseStyleID.Shoot : ItemUseStyleID.Swing;
            return true;
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
            {
                knockback *= SpazmaglaiveData.Knockback / RetiglaiveData.Knockback;
                damage = (int)(damage * SpazmaglaiveData.BaseDamage / (float)RetiglaiveData.BaseDamage);
                type = SpazmaglaiveData.ID;
                velocity *= SpazmaglaiveData.ThrowVelocity / RetiglaiveData.ThrowVelocity;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<TwinRangs>()
            .AddIngredient<EnergizerTwins>()
            .AddIngredient<AbomEnergy>(10)
            .AddTile<CrucibleCosmosSheet>()

            .Register();
        }
    }
}