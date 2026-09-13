using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Minions;
using FargowiltasSouls.Content.Items.Weapons.BossDrops;
using FargowiltasSouls.Content.Projectiles.Weapons.Minions;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Misc
{
    public class SoulLight : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Misc", Name);

        public override void SetStaticDefaults()
        {
            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<Soulpiercer>();
        }

        public override void SetDefaults()
        {
            Item.mana = 10;
            Item.damage = 12;
            Item.useStyle = ItemUseStyleID.RaiseLamp;
            Item.shootSpeed = 14f;
            Item.width = 36;
            Item.height = 16;
            Item.UseSound = SoundID.Zombie54 with { Pitch = 0.5f, MaxInstances = 3 };
            Item.useAnimation = 37;
            Item.useTime = 37;
            Item.noMelee = true;
            Item.value = Item.sellPrice(0, 0, 40);
            Item.knockBack = 2f;
            Item.rare = ItemRarityID.Blue;
            Item.DamageType = DamageClass.Summon;
            Item.shoot = ModContent.ProjectileType<SoulMinion>();
            Item.buffType = ModContent.BuffType<SoulMinionBuff>();
        }

        public override void UseStyle(Player player, Rectangle heldItemFrame)
        {
            Lighting.AddLight(player.itemLocation + new Vector2(30 * player.direction, -25), Color.Purple.ToVector3() * 1.5f);
            player.itemLocation -= new Vector2(2 * player.direction, 0);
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