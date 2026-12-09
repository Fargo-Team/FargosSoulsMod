using Fargowiltas.Content.Items.Summons.SwarmSummons.Energizers;
using Fargowiltas.Content.Items.Tiles;
 
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Items.Weapons.BossDrops;
using FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops;
using FargowiltasSouls.Content.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.SwarmDrops
{
    [LegacyName("DragonBreath2")]
    public class DragonsDemise : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.SwarmDrops.DragonsDemise.KEY;
        public int skullTimer;

        public override void SetDefaults()
        {
            Item.damage = 190;
            Item.knockBack = 1f;
            Item.shootSpeed = 12f;

            Item.useStyle = ItemUseStyleID.Shoot;
            Item.autoReuse = true;
            Item.useAnimation = 30;
            Item.useTime = 6;
            Item.width = 122;
            Item.height = 62;
            Item.shoot = ModContent.ProjectileType<HellFlame>();
            Item.useAmmo = AmmoID.Gel;
            Item.UseSound = SoundID.DD2_BetsyFlameBreath with { Volume = 0.66f};

            Item.noMelee = true;
            Item.value = Item.sellPrice(0, 50);
            Item.rare = ModContent.RarityType<AbominableRarity>();
            Item.DamageType = DamageClass.Ranged;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position + Vector2.Normalize(velocity) * 60f, velocity.RotatedByRandom(MathHelper.ToRadians(5)), type, damage, knockback, player.whoAmI, Main.rand.Next(3));

            if (--skullTimer < 0)
            {
                skullTimer = 5;
                SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot with { Volume = 0.66f}, player.Center);
                Projectile.NewProjectile(source, position, 2f * velocity,//.RotatedByRandom(MathHelper.Pi / 18),
                    ModContent.ProjectileType<DragonFireball>(), damage, knockback * 6f, player.whoAmI);
            }
            return false;
        }

        public override bool CanConsumeAmmo(Item ammo, Player player)
        {
            return Main.rand.NextBool(3);
        }

        //make them hold it different
        public override Vector2? HoldoutOffset()
        {
            return new Vector2(-30, 0);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<DragonBreath>()
            .AddIngredient<EnergizerBetsy>()
            .AddIngredient<AbomEnergy>(10)
            .AddTile<CrucibleCosmosSheet>()
            .Register();
        }
    }
}