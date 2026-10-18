using System;
using FargowiltasSouls.Content.Projectiles.Weapons.Misc;
using Terraria;
using Terraria.Audio;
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
            position = Main.MouseWorld;
            if (Math.Abs(player.Center.X - position.X) > 70f)
                position.X = player.Center.X + 70f * dir;
            if (Math.Abs(player.Center.X - position.X) < 24f)
                position.X = player.Center.X + 24f * dir;
            if (Math.Abs(player.Center.Y - position.Y) > 400f)
                position.Y = player.Center.Y + 400f * velocity.Y.NonZeroSign();

            position = FargoSoulsUtil.FindGround(position, true);
            if (MathF.Abs(position.Y - player.Center.Y) > player.height * 8)
            {
                Vector2 tryAgain = FargoSoulsUtil.FindGround(new Vector2(position.X, player.Center.Y), true);
                if (MathF.Abs(tryAgain.Y - player.Center.Y) <= player.height * 8)
                {
                    position = tryAgain;
                }
                else //aerial backfire
                {
                    position = player.Center;
                    for (int i = -1; i <= 1; i++)
                    {
                        SoundEngine.PlaySound(SoundID.Item39 with { PitchVariance = 0.5f, MaxInstances = 5 }, position);
                        SoundEngine.PlaySound(SoundID.Grass with { Pitch = 0.5f, PitchVariance = 0.5f, MaxInstances = 5, Volume = 0.8f }, position);
                        Projectile.NewProjectile(source, position + velocity * 4f, velocity.RotatedBy(0.4f * i) / 4f, type, damage, knockback, ai0: 5, ai1: -1, ai2: i == 0 ? 1.4f : 1.2f);
                    }
                    return false;
                }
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
