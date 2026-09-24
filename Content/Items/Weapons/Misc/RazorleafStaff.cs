using FargowiltasSouls.Content.Projectiles.Weapons.Misc;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace FargowiltasSouls.Content.Items.Weapons.Misc
{
    public class RazorleafStaff : ModItem
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.Misc.RazorleafStaff.KEY;
        public override void SetStaticDefaults()
        {
            Item.staff[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 30;
            Item.value = Item.sellPrice(silver: 20);
            Item.rare = ItemRarityID.Blue;
            Item.noMelee = true;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 60;
            Item.useAnimation = 60;
            Item.UseSound = SoundID.Item39;
            Item.knockBack = 3;
            Item.damage = 20;
            Item.shootSpeed = 10;
            Item.DamageType = DamageClass.Magic;
            Item.shoot = ModContent.ProjectileType<Razorleaf>();
            Item.mana = 14;
            Item.autoReuse = true;
            base.SetDefaults();
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int dir = velocity.X.NonZeroSign();

            position = FargoSoulsUtil.FindGround(player.Center + dir * Vector2.UnitX * 70, true);
            if (MathF.Abs(position.Y - player.Center.Y) > player.height * 8)
            {
                position = player.Center;
                //velocity = -Vector2.UnitY + Vector2.UnitX * dir * 0.1f;
                Projectile.NewProjectile(source, position, velocity / 3f, type, damage, knockback, ai1: -1, ai2: 1.4f);
                return false;
            }

            Tile t = Framing.GetTileSafely(position.ToTileCoordinates());
            float slopeOffset = t.IsHalfBlock || t.TopSlope ? -8f : t.BottomSlope ? -16f : 0;
            position.Y -= 12 + slopeOffset;
            velocity = -Vector2.UnitY + Vector2.UnitX * dir * 0.1f;
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, ai1: -1, ai2: 1.4f);

            return false;
        }
    }
}
