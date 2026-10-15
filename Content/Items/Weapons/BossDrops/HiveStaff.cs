 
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
        public override string Texture => FargoTexture.Content.Items.Weapons.BossDrops.HiveStaff.KEY;
        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<TheSmallSting>();
            ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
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
            Tile tile = Framing.GetTileSafely(Main.MouseWorld.ToTileCoordinates());
            if (tile.HasTile && !tile.IsActuated)
            {
                return false;
            }
            else
            {
                if (Main.myPlayer == player.whoAmI)
                {
                    Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, ModContent.ProjectileType<HiveHornet>(), 0, knockback, player.whoAmI);
                }
                player.UpdateMaxTurrets();
            }

            return false;
        }
    }
}