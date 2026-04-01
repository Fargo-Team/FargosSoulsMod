using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Minions;
using FargowiltasSouls.Content.Items.BossBags;
using FargowiltasSouls.Content.Projectiles.Weapons.Minions;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Challengers
{
    public class KamikazeSquirrelStaff : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Challengers", Name);

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            FargoItemSets.SacrificeCountDefault[Type] = 1;
        }

        public override void SetDefaults()
        {
            Item.damage = 8;
            Item.DamageType = DamageClass.Summon;
            Item.width = 50;
            Item.height = 50;
            Item.useTime = 28;
            Item.useAnimation = 28;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 1;
            Item.value = Item.sellPrice(0, 0, 50);
            Item.rare = ItemRarityID.Blue;
            Item.UseSound = SoundID.Item44;
            Item.autoReuse = true;
            Item.buffType = ModContent.BuffType<DynamiteSquirrelBuff>();
            Item.shoot = ModContent.ProjectileType<DynamiteSquirrel>();
            Item.shootSpeed = 8f;
            Item.mana = 10;
            Item.noMelee = true;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.AddBuff(ModContent.BuffType<DynamiteSquirrelBuff>(), 2);
            for (int i = 0; i < 18; i++)
            {
                Dust d = Dust.NewDustPerfect(Main.MouseWorld + Main.rand.NextVector2Square(-10, 10), DustID.Smoke, Alpha: 100, Scale: 1.5f);
                d.velocity *= 0.3f;
            }
            StatModifier statModifier = new(1f, 1f);
            CombinedHooks.ModifyWeaponDamage(player, Item, ref statModifier);
            player.SpawnMinionOnCursor(source, player.whoAmI, type, (int)statModifier.ApplyTo(Item.damage), knockback, default, new(0, -Item.shootSpeed));
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient<TrojanSquirrelBag>(2).AddTile(TileID.Solidifier).DisableDecraft().Register();
        }
    }
}