using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.ModPlayers;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class CrimsonEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override Color nameColor => new(200, 54, 75);


        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Green;
            Item.value = 50000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddEffect<CrimsonEffect>(Item);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.CrimsonHelmet)
                .AddIngredient(ItemID.CrimsonScalemail)
                .AddIngredient(ItemID.CrimsonGreaves)
                .AddIngredient(ItemID.TheUndertaker)
                .AddIngredient(ItemID.TheMeatball)
                .AddIngredient(ItemID.CrimsonHeart)

                .AddTile<EnchantedTreeSheet>()
                .Register();
        }
    }
    public class CrimsonEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<NatureHeader>();
        public override int ToggleItemType => ModContent.ItemType<CrimsonEnchant>();
        public override void PostUpdateEquips(Player player)
        {
            if (player.HasBuff(BuffID.PotionSickness) || !player.HasEffectEnchant<CrimsonEffect>())
                return;
            player.moveSpeed += player.ForceEffect<CrimsonEffect>() ? 0.4f : 0.25f;
        }
        public override void OnHitNPCEither(Player player, NPC target, NPC.HitInfo hitInfo, DamageClass damageClass, int baseDamage, Projectile projectile, Item item)
        {
            if (player.HasBuff(BuffID.PotionSickness) || !player.HasEffectEnchant<CrimsonEffect>())
                return;

            bool wiz = player.ForceEffect<CrimsonEffect>();

            if (!wiz && !Main.rand.NextBool(4))
                return;

            int heal = wiz ? 4 : 2; // increase to buff how much health per proc
            float mult = wiz ? 2 : 3; // increase to nerf by decreasing cap

            if (!target.Hostile() || !target.canGhostHeal)
                return;

            int lowestHealthCheck = player.statLifeMax2 - player.statLife;

            heal = Math.Min(heal, lowestHealthCheck);

            if (heal <= 0 || player.lifeSteal <= 0f || player.moonLeech)
                return;

            player.lifeSteal -= heal * mult;
            if (player.whoAmI == Main.myPlayer)
                Projectile.NewProjectile(player.GetSource_EffectItem<CrimsonEffect>(), target.Center, Vector2.Zero, ProjectileID.VampireHeal, 0, 0f, player.whoAmI, player.whoAmI, heal);
        }
    }
}
