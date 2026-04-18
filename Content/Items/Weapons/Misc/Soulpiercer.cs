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
    public class Soulpiercer : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Misc", Name);
        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(5, 5));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
        }
        public override void SetDefaults()
        {
            Item.damage = 36;
            Item.knockBack = 6f;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 20;
            Item.useTime = 20;
            Item.reuseDelay = 30;
            Item.shootSpeed = 1f;
            Item.width = 64;
            Item.height = 64;
            Item.rare = ItemRarityID.Green;
            //Item.UseSound = SoundID.Item1;
            
            Item.value = Item.sellPrice(0, 0, 40);
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.useTurn = false;
            Item.DamageType = DamageClass.Ranged;
            Item.autoReuse = true;

            Item.shoot = ModContent.ProjectileType<SoulpiercerProj>();
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, ai1: (int)(Item.useTime / player.FargoSouls().CachedAttackSpeed));
            return false;
        }
    }
}