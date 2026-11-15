using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Content.Rarities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.DemonKing
{
    public class StaffOfUnleashedOcean : PatreonModItem, IFloatingLootItem
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ItemID.Sets.StaffMinionSlotsRequired[Item.type] = 1;
        }

        public override void SetDefaults()
        {
            Item.damage = 70;
            Item.DamageType = DamageClass.Summon;
            Item.mana = 10;
            Item.width = 26;
            Item.height = 28;
            Item.useTime = 36;
            Item.useAnimation = 36;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.knockBack = 4f;
            Item.rare = ModContent.RarityType<AbominableRarity>();
            Item.UseSound = SoundID.Zombie20;
            Item.shoot = ModContent.ProjectileType<DukeFishronMinion>();
            Item.shootSpeed = 10f;
            Item.buffType = ModContent.BuffType<DukeFishronBuff>();
            Item.autoReuse = true;
            Item.value = Item.sellPrice(0, 50);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.AddBuff(Item.buffType, 2);
            StatModifier statModifier = new(1f, 1f);
            CombinedHooks.ModifyWeaponDamage(player, Item, ref statModifier);
            player.SpawnMinionOnCursor(source, player.whoAmI, type, (int)statModifier.ApplyTo(Item.damage), knockback, default, velocity);
            return false;
        }
    }
}
