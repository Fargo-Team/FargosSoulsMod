using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.BallisticBanana
{
    public class DragonSupportStaff : PatreonModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.StaffMinionSlotsRequired[Type] = 1f;
        }

        public override void SetDefaults()
        {
            Item.damage = 24;
            Item.DamageType = DamageClass.Summon;
            Item.mana = 10;
            Item.width = 36;
            Item.height = 36;
            Item.useTime = 36;
            Item.useAnimation = 36;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.knockBack = 3f;
            Item.UseSound = SoundID.DD2_WyvernHurt;
            Item.shoot = ModContent.ProjectileType<DragonSupportMinion>();
            Item.shootSpeed = 10f;
            Item.buffType = ModContent.BuffType<DragonSupportBuff>();
            Item.value = Item.sellPrice(0, 4);

            //rare lava fishing drops are lime instead of following normal rules
            //this is pretty weird but its necessary to make it noticeable as a rare drop when using sonar potion
            //if there are complaints of people not knowing this items tiering, feel free to change this
            Item.rare = ItemRarityID.Lime;
        }

        public override bool CanUseItem(Player player)
        {
            if (player.ownedProjectileCounts[Item.shoot] > 0)
                return false;
            return base.CanUseItem(player);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.AddBuff(Item.buffType, 2);
            StatModifier statModifier = new(1f, 1f);
            CombinedHooks.ModifyWeaponDamage(player, Item, ref statModifier);
            player.SpawnMinionOnCursor(source, player.whoAmI, type, (int)statModifier.ApplyTo(Item.damage), knockback);
            return false;
        }
    }
}
