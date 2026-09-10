using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Jungle;
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace FargowiltasSouls.Content.Items.Weapons.BossDrops
{
    public class HiveStaff : SoulsItem
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/BossDrops", Name);
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<TheSmallSting>();
        }

        public override void SetDefaults()
        {
            Item.damage = 10;
            Item.mana = 10;
            Item.knockBack = 0.25f;
            Item.DamageType = DamageClass.Summon;
            Item.sentry = true;
            Item.width = 24;
            Item.height = 24;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.UseSound = SoundID.Item78;
            Item.value = Item.sellPrice(0, 2);
            Item.rare = ItemRarityID.Orange;
            Item.shoot = ModContent.ProjectileType<HiveSentry>();
            Item.shootSpeed = 20f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Vector2 offset = new Vector2(-4,55);
            Tile tile = Main.tile[Main.MouseWorld.ToTileCoordinates()];
            if (tile.HasTile)
            {
                return false;
            }
            else
            {
                int hornet = Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, ModContent.ProjectileType<HiveHornet>(), 0, knockback, player.whoAmI);
                int hive = Projectile.NewProjectile(source, Main.MouseWorld + offset, Vector2.Zero, type, damage, knockback, player.whoAmI);
                Main.projectile[hornet].ai[2] = Main.projectile[hive].identity;
                Main.projectile[hive].ai[2] = Main.projectile[hornet].identity;

                if (hive.IsWithinBounds(Main.maxProjectiles))
                    Main.projectile[hive].originalDamage = Item.damage;

                player.UpdateMaxTurrets();
            }

            return false;
        }
    }
}