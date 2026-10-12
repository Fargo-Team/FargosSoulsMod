using System.Linq;
using Fargowiltas.Content.Items.Summons.SwarmSummons.Energizers;
using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Items.Weapons.BossDrops;
using FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops;
using FargowiltasSouls.Content.Rarities;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.SwarmDrops
{
    public class TwilightTome : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.SwarmDrops.TwilightTome.KEY;
        public int timer;
        public bool lastItemUse;
        public override void SetStaticDefaults()
        {
            ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.noMelee = true;
            Item.damage = 610;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 40;
            Item.rare = ModContent.RarityType<CosmosRarity>();
            Item.width = 44;
            Item.height = 48;
            Item.useTime = 45;
            Item.useAnimation = 45;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.UseSound = SoundID.Item8;
            Item.shoot = ModContent.ProjectileType<TwilightStar>();
            Item.shootSpeed = 10f;
            Item.knockBack = 2f;
            Item.autoReuse = true;
            Item.channel = true;

            Item.value = Item.sellPrice(0, 20);
        }

        public override Vector2? HoldoutOffset()
        {
            return null;
        }

        public override bool CanUseItem(Player player)
        {
            bool starCount = Main.projectile.Where(p => p.active && p.type == Item.shoot && p.ai[1] < 4 && p.owner == player.whoAmI).Count() < 3;
            Item.UseSound = SoundID.Item8 with { Volume = starCount ? 1f : 0f };
            return base.CanUseItem(player) && timer == 0;
        }

        public override bool CanShoot(Player player)
        {
            return Main.projectile.Where(p => p.active && p.type == Item.shoot && p.ai[1] < 4 && p.owner == player.whoAmI).Count() < 9 && base.CanShoot(player);
        }

        public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
        {
            if (!CanShoot(player))
            {
                mult *= 0;
                player.manaRegenDelay = player.maxRegenDelay;
            }
        }

        public override void HoldItem(Player player)
        {
            if (timer > 0)
            {
                timer--;
            }
            if (!player.controlUseItem && lastItemUse && timer == 0)
            {
                timer = Item.useTime + 5;
            }
            lastItemUse = player.controlUseItem;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, Item.shoot, damage, knockback, player.whoAmI);
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<DarkTome>()
            .AddIngredient<EnergizerDarkMage>()
            .AddIngredient(ItemID.LunarBar, 10)

            .AddTile<LuminiteOmniforgeTile>()

            .Register();
        }
    }
}
