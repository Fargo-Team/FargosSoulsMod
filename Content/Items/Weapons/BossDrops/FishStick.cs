 
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.BossDrops
{
    public class FishStick : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.BossDrops.FishStick.KEY;
        public override void SetStaticDefaults()
        {
            ItemID.Sets.IsRangedSpecialistWeapon[Item.type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 120;
            Item.DamageType = DamageClass.Ranged;
            //Item.mana = 10;
            Item.width = 24;
            Item.height = 24;
            Item.useTime = 16;
            Item.useAnimation = 16;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.UseSound = SoundID.Item1;
            Item.value = Item.sellPrice(0, 10);
            Item.rare = ItemRarityID.Yellow;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<FishStickProj>();
            Item.shootSpeed = 35f;
            Item.noUseGraphic = true;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            Item.shoot = player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed
                ? ModContent.ProjectileType<FishStickWhirlpool>()
                : ModContent.ProjectileType<FishStickProj>();

            return base.CanUseItem(player);
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.whoAmI == Main.myPlayer && player.altFunctionUse != ItemAlternativeFunctionID.ActivatedAndUsed)
            {
                FishStickProj.ShootSharks(Main.MouseWorld, velocity.Length(), source, damage, knockback);
            }
            return base.Shoot(player, source, position, velocity, type, damage, knockback);
        }
    }
}