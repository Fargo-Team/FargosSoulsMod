 
using FargowiltasSouls.Content.Projectiles.Weapons.Misc;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Misc
{
    public class DeathBloom : ModItem
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.Misc.DeathBloom.KEY;
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override void SetStaticDefaults()
        {
            ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 46;
            Item.value = Item.sellPrice(copper: 70);
            Item.rare = ItemRarityID.Blue;
            Item.noMelee = true;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.UseSound = SoundID.Item20;
            Item.knockBack = 2f;
            Item.damage = 11;
            Item.mana = 10;
            Item.DamageType = DamageClass.Summon;
            Item.sentry = true;
            Item.shoot = ModContent.ProjectileType<CorpseFlower>();
            Item.shootSpeed = 20f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.FindSentryRestingSpot(type, out int XPosition, out int YPosition, out _);
            position = new Vector2(XPosition, YPosition - ContentSamples.ProjectilesByType[type].height / 2);
            int p = Projectile.NewProjectile(source, position, Vector2.Zero, type, damage, knockback, player.whoAmI);
            if (p.IsWithinBounds(Main.maxProjectiles))
                Main.projectile[p].originalDamage = Item.damage;
            player.UpdateMaxTurrets();
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ClayPot)
                .AddIngredient(ItemID.Deathweed, 3)
                .AddIngredient(ItemID.FallenStar)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}