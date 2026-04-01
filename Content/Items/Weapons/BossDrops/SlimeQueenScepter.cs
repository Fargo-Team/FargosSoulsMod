using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Minions;
using FargowiltasSouls.Content.Projectiles.Weapons.Minions;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.BossDrops
{
    public class SlimeQueenScepter : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/BossDrops", Name);

        public override void SetStaticDefaults()
        {
            ItemID.Sets.StaffMinionSlotsRequired[Type] = 1;
        }

        public override void SetDefaults()
        {
            Item.mana = 10;
            Item.damage = 45;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.shootSpeed = 1f;
            Item.shoot = ModContent.ProjectileType<GelatinMinion>();
            Item.width = 26;
            Item.height = 28;
            Item.UseSound = SoundID.Item44;
            Item.useAnimation = 36;
            Item.useTime = 36;
            Item.rare = ItemRarityID.Pink;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.DamageType = DamageClass.Summon;
            Item.value = Item.sellPrice(0, 10, 0, 0);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.AddBuff(ModContent.BuffType<GelatinMinionBuff>(), 2);
            StatModifier statModifier = new(1f, 1f);
            CombinedHooks.ModifyWeaponDamage(player, Item, ref statModifier);
            player.SpawnMinionOnCursor(source, player.whoAmI, type, (int)statModifier.ApplyTo(Item.damage), knockback, default, velocity);
            return false;
        }
    }
}
